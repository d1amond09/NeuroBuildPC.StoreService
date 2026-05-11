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
		return await FindAll(trackChanges).ToSearchedSortedPagedListAsync(p);
	}
}
