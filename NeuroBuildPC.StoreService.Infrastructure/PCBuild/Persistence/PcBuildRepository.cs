using Microsoft.EntityFrameworkCore;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Domain.Aggregates;
using NeuroBuildPC.StoreService.Infrastructure.Common.Persistence;

namespace NeuroBuildPC.StoreService.Infrastructure.PCBuild.Persistence;

public class PcBuildRepository(AppDbContext db) : RepositoryBase<PcBuild>(db), IPcBuildRepository
{
	public async Task<PcBuild?> GetBuildAsync(Guid id, bool trackChanges) =>
		await FindByCondition(b => b.Id == id, trackChanges)
			.Include(b => b.SelectedCpu)
			.Include(b => b.SelectedMotherboard)
			.Include(b => b.SelectedGpu)
			.Include(b => b.Storages)
			.SingleOrDefaultAsync();

	public void CreateBuild(PcBuild build) => Create(build);
	public void DeleteBuild(PcBuild build) => Delete(build);
}
