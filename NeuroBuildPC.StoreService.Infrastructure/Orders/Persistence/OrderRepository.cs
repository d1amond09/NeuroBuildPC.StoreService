using Microsoft.EntityFrameworkCore;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Domain.Aggregates;
using NeuroBuildPC.StoreService.Infrastructure.Common.Persistence;

namespace NeuroBuildPC.StoreService.Infrastructure.Orders.Persistence;

public class OrderRepository(AppDbContext db) : RepositoryBase<Order>(db), IOrderRepository
{
	public async Task<IEnumerable<Order>> GetAllOrdersAsync(bool trackChanges) =>
		await FindAll(trackChanges)
			.Include(o => o.Build)
			.OrderByDescending(o => o.CreatedAt)
			.ToListAsync();

	public async Task<IEnumerable<Order>> GetUserOrdersAsync(Guid userId, bool trackChanges) =>
		await FindByCondition(o => o.UserId == userId, trackChanges)
			.Include(o => o.Build)
			.OrderByDescending(o => o.CreatedAt)
			.ToListAsync();

	public async Task<Order?> GetOrderByIdAsync(Guid id, bool trackChanges) =>
		await FindByCondition(o => o.Id == id, trackChanges)
			.Include(o => o.Build)
			.SingleOrDefaultAsync();

	public void CreateOrder(Order order) => Create(order);

	public void DeleteOrder(Order order) => Delete(order);
}
