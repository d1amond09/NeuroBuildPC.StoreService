using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;
using NeuroBuildPC.StoreService.Domain.Common;
using NeuroBuildPC.StoreService.Infrastructure.Common.Persistence.Extensions;
using Microsoft.EntityFrameworkCore;

namespace NeuroBuildPC.StoreService.Infrastructure.Common.Persistence.Repositories;

public abstract class ComponentRepository<T, P>(AppDbContext db) : RepositoryBase<T>(db), IComponentRepository<T, P>
	where T : PcComponent where P : ComponentParameters
{
	public virtual async Task<PagedList<T>> GetAllAsync(P p, bool trackChanges)
	{
		var items = FindAll(trackChanges).Search(p.SearchTerm).Sort(p.OrderBy);
		return await PagedList<T>.ToPagedListAsync(items, p.PageNumber, p.PageSize);
	}

	public async Task<T?> GetByIdAsync(Guid id, bool trackChanges) =>
		await FindByCondition(e => e.Id == id, trackChanges).SingleOrDefaultAsync();

	public void CreateEntity(T entity) => Create(entity);
	public void DeleteEntity(T entity) => Delete(entity);
}
