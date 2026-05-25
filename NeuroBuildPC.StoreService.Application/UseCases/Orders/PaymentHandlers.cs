using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.UseCases.Orders.Commands.InitPayment;
using NeuroBuildPC.StoreService.Application.UseCases.Orders.Commands.PaymentCallback;
using NeuroBuildPC.StoreService.Domain.Aggregates;
using System.Globalization;

namespace NeuroBuildPC.StoreService.Application.UseCases.Orders;

public class PaymentHandlers(IRepositoryManager repository, IWebPayService webPayService) :
	IRequestHandler<InitPaymentCommand, string?>
{
	public async Task<string?> Handle(InitPaymentCommand request, CancellationToken ct)
	{
		var order = await repository.Order.GetOrderByIdAsync(request.OrderId, true);
		if (order == null || order.Status != Domain.Aggregates.OrderStatus.Pending)
			return null;

		string redirectUrl = await webPayService.CreatePaymentSessionAsync(order, ct);

		return redirectUrl;
	}

	public async Task<bool> Handle(WebPayCallbackCommand request, CancellationToken ct)
	{
		var isValidSignature = webPayService.ValidateNotifySignature(
			request.BatchTimestamp, request.CurrencyId, request.Amount,
			request.PaymentMethod, request.OrderId, request.SiteOrderId,
			request.TransactionId, request.PaymentType, request.RrCode, request.Signature);

		if (!isValidSignature)
		{
			return false;
		}

		if (!Guid.TryParse(request.SiteOrderId, out var orderGuid))
			return false;

		var order = await repository.Order.GetOrderByIdAsync(orderGuid, true);

		if (order == null)
			return false;

		if (order.Status != OrderStatus.Pending)
			return true;

		if (decimal.TryParse(request.Amount, NumberStyles.Any, CultureInfo.InvariantCulture, out var paidAmount))
		{
			if (Math.Abs(order.TotalPrice - paidAmount) > 0.01m)
			{
				return false;
			}
		}

		var methodName = string.IsNullOrWhiteSpace(request.PaymentMethod)
			? "WebPay (Банковская карта)"
			: $"WebPay ({request.PaymentMethod})";

		order.Pay(request.TransactionId, methodName);

		await repository.SaveAsync();

		return true;
	}
}