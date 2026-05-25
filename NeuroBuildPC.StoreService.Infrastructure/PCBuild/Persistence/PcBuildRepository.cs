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
			.Include(b => b.Storages).ThenInclude(s => s.Storage)
			.Filter(p)
			.Search(p.SearchTerm)
			.Sort(p.OrderBy);

		return await PagedList<PcBuild>.ToPagedListAsync(builds, p.PageNumber, p.PageSize);
	}

	public async Task<PcBuild?> GetBuildAsync(Guid id, bool trackChanges) =>
		await FindByCondition(b => b.Id == id, trackChanges)
			.Include(b => b.SelectedCpu)
				.ThenInclude(c => c.SocketType)
			.Include(b => b.SelectedCpu)
				.ThenInclude(c => c.SupportedMemory)

			.Include(b => b.SelectedCase)
				.ThenInclude(c => c.MaxMotherboardSize)

			.Include(b => b.SelectedCooler)
				.ThenInclude(c => c.CoolerType)
			.Include(b => b.SelectedCooler)
				.ThenInclude(c => c.SupportedSockets)

			.Include(b => b.SelectedRam)
				.ThenInclude(c => c.MemoryType)

			.Include(b => b.SelectedPsu)
				.ThenInclude(c => c.FormFactor)

			.Include(b => b.SelectedMotherboard)
				.ThenInclude(c => c.FormFactor)
			.Include(b => b.SelectedMotherboard)
				.ThenInclude(c => c.SupportedMemory)
			.Include(b => b.SelectedMotherboard)
				.ThenInclude(c => c.SocketType)

			.Include(b => b.SelectedGpu)


			.Include(b => b.Storages).ThenInclude(s => s.Storage).ThenInclude(st => st.StorageType)

			.SingleOrDefaultAsync();

	public void CreateBuild(PcBuild build) => Create(build);
	public void DeleteBuild(PcBuild build) => Delete(build);
}
