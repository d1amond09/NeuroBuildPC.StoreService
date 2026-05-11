using Microsoft.EntityFrameworkCore;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;
using NeuroBuildPC.StoreService.Domain.Aggregates;
using NeuroBuildPC.StoreService.Infrastructure.Common.Persistence;
using NeuroBuildPC.StoreService.Infrastructure.Common.Persistence.Extensions;

namespace NeuroBuildPC.StoreService.Infrastructure.PCBuild.Persistence;

public class PcBuildRepository(AppDbContext db) : RepositoryBase<PcBuild>(db), IPcBuildRepository
{
	public async Task<PagedList<PcBuild>> GetBuildsAsync(PcBuildParameters p, bool trackChanges)
	{
		var builds = FindAll(trackChanges)
			.Include(b => b.SelectedCpu).ThenInclude(c => c.Manufacturer)
			.Include(b => b.SelectedMotherboard)
			.Include(b => b.SelectedGpu)
			.Include(b => b.SelectedRam)
			.Include(b => b.SelectedPsu)
			.Include(b => b.SelectedCase)
			 .Include(b => b.SelectedCooler).ThenInclude(c => c.CoolerType)
			.Include(b => b.Storages)
			.Filter(p)
			.Search(p.SearchTerm)
			.Sort(p.OrderBy);

		return await PagedList<PcBuild>.ToPagedListAsync(builds, p.PageNumber, p.PageSize);
	}

	public async Task<PcBuild?> GetBuildAsync(Guid id, bool trackChanges) =>
		await FindByCondition(b => b.Id == id, trackChanges)
			.Include(b => b.SelectedCpu)
			.Include(b => b.SelectedCase)
			.Include(b => b.SelectedCooler)
			.Include(b => b.SelectedRam)
			.Include(b => b.SelectedPsu)
			.Include(b => b.SelectedMotherboard)
			.Include(b => b.SelectedGpu)
			.Include(b => b.Storages)
			.SingleOrDefaultAsync();

	public void CreateBuild(PcBuild build) => Create(build);
	public void DeleteBuild(PcBuild build) => Delete(build);
}
