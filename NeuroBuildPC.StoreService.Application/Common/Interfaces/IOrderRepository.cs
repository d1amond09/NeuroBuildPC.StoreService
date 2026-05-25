using NeuroBuildPC.StoreService.Domain.Aggregates;

namespace NeuroBuildPC.StoreService.Application.Common.Interfaces;

public interface IOrderRepository
{
	Task<IEnumerable<Order>> GetAllOrdersAsync(bool trackChanges);
	Task<IEnumerable<Order>> GetUserOrdersAsync(Guid userId, bool trackChanges);
	Task<Order?> GetOrderByIdAsync(Guid id, bool trackChanges);
	void CreateOrder(Order order);
	void DeleteOrder(Order order);

}