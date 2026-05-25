using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.UseCases.Orders.Commands.CreateOrder;
using NeuroBuildPC.StoreService.Application.UseCases.Orders.Commands.DeleteOrder;
using NeuroBuildPC.StoreService.Application.UseCases.Orders.Commands.PayOrder;
using NeuroBuildPC.StoreService.Application.UseCases.Orders.Commands.UpdateOrderStatus;
using NeuroBuildPC.StoreService.Application.UseCases.Orders.Queries.GetOrders;
using NeuroBuildPC.StoreService.Application.UseCases.Orders.Queries.GetUserOrders;
using NeuroBuildPC.StoreService.Domain.Aggregates;

namespace NeuroBuildPC.StoreService.Application.UseCases.Orders;

public class OrderHandlers(IRepositoryManager repository) :
	IRequestHandler<CreateOrderCommand, Order>,
	IRequestHandler<UpdateOrderStatusCommand, bool>,
	IRequestHandler<GetUserOrdersQuery, IEnumerable<Order>>,
	IRequestHandler<GetOrdersQuery, IEnumerable<Order>>,
	IRequestHandler<DeleteOrderCommand, bool>
{
	public async Task<Order> Handle(CreateOrderCommand request, CancellationToken ct)
	{
		var build = await repository.PcBuild.GetBuildAsync(request.BuildId, false) ?? throw new Exception("Build not found");

		if (!build.IsAiChecked || build.AiCompatibilityScore < 0.7)
			throw new InvalidOperationException("Оплата недоступна: сборка не проверена ИИ или оценка совместимости ниже 70%.");

		var order = new Order(request.UserId, request.BuildId, build.CalculateTotalPrice());
		build.MarkAsOrdered();
		repository.Order.CreateOrder(order);
		await repository.SaveAsync();
		return order;
	}

	public async Task<bool> Handle(PayOrderCommand request, CancellationToken ct)
	{
		var order = await repository.Order.GetOrderByIdAsync(request.OrderId, true);
		if (order == null) return false;

		//order.Pay(request.UserId, request.PaymentMethod);
		await repository.SaveAsync();
		return true;
	}

	public async Task<bool> Handle(UpdateOrderStatusCommand request, CancellationToken ct)
	{
		var order = await repository.Order.GetOrderByIdAsync(request.OrderId, true);
		if (order == null) return false;
		order.UpdateStatus(request.Status, request.AdminId);
		await repository.SaveAsync();
		return true;
	}

	public async Task<IEnumerable<Order>> Handle(GetUserOrdersQuery request, CancellationToken ct) =>
		await repository.Order.GetUserOrdersAsync(request.UserId, false);

	public async Task<IEnumerable<Order>> Handle(GetOrdersQuery request, CancellationToken ct) =>
		await repository.Order.GetAllOrdersAsync(false);


	public async Task<bool> Handle(DeleteOrderCommand request, CancellationToken ct)
	{
		var order = await repository.Order.GetOrderByIdAsync(request.OrderId, true);
		if (order == null) return false;

		if (order.Status != OrderStatus.Pending)
			throw new InvalidOperationException("Нельзя отменить оплаченный заказ.");

		var build = await repository.PcBuild.GetBuildAsync(order.BuildId, true);
		build?.RestoreFromOrder();

		repository.Order.DeleteOrder(order);
		await repository.SaveAsync();
		return true;
	}
}
