using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;
using NeuroBuildPC.StoreService.Domain.Components;
using NeuroBuildPC.StoreService.Infrastructure.Common.Persistence;
using NeuroBuildPC.StoreService.Infrastructure.Common.Persistence.Repositories;
using NeuroBuildPC.StoreService.Infrastructure.Common.Persistence.Extensions;

namespace NeuroBuildPC.StoreService.Infrastructure.Components.Persistence;

public class CpuRepository(AppDbContext db) : ComponentRepository<Cpu, CpuParameters>(db), ICpuRepository
{
	public override async Task<PagedList<Cpu>> GetAllAsync(CpuParameters p, bool trackChanges) => 
		await FindAll(trackChanges).Filter(p).ToSearchedSortedPagedListAsync(p);
}

public class MotherboardRepository(AppDbContext db) : ComponentRepository<Motherboard, MotherboardParameters>(db), IMotherboardRepository
{
	public override async Task<PagedList<Motherboard>> GetAllAsync(MotherboardParameters p, bool trackChanges) =>
		await FindAll(trackChanges).Filter(p).ToSearchedSortedPagedListAsync(p);
}

public class GpuRepository(AppDbContext db) : ComponentRepository<Gpu, GpuParameters>(db), IGpuRepository
{
	public override async Task<PagedList<Gpu>> GetAllAsync(GpuParameters p, bool trackChanges) =>
		await FindAll(trackChanges).Filter(p).ToSearchedSortedPagedListAsync(p);
}

public class RamRepository(AppDbContext db) : ComponentRepository<Ram, RamParameters>(db), IRamRepository
{
	public override async Task<PagedList<Ram>> GetAllAsync(RamParameters p, bool trackChanges) =>
		await FindAll(trackChanges).Filter(p).ToSearchedSortedPagedListAsync(p);
}

public class PsuRepository(AppDbContext db) : ComponentRepository<PowerSupply, PsuParameters>(db), IPsuRepository
{
	public override async Task<PagedList<PowerSupply>> GetAllAsync(PsuParameters p, bool trackChanges) =>
		await FindAll(trackChanges).Filter(p).ToSearchedSortedPagedListAsync(p);
}

public class PcCaseRepository(AppDbContext db) : ComponentRepository<PcCase, CaseParameters>(db), ICaseRepository
{
	public override async Task<PagedList<PcCase>> GetAllAsync(CaseParameters p, bool trackChanges) =>
		await FindAll(trackChanges).Filter(p).ToSearchedSortedPagedListAsync(p);
}

public class StorageRepository(AppDbContext db) : ComponentRepository<Storage, StorageParameters>(db), IStorageRepository
{
	public override async Task<PagedList<Storage>> GetAllAsync(StorageParameters p, bool trackChanges) =>
		await FindAll(trackChanges).Filter(p).ToSearchedSortedPagedListAsync(p);
}

public class CoolerRepository(AppDbContext db) : ComponentRepository<Cooler, CoolerParameters>(db), ICoolerRepository
{
	public override async Task<PagedList<Cooler>> GetAllAsync(CoolerParameters p, bool trackChanges) =>
		await FindAll(trackChanges).Filter(p).ToSearchedSortedPagedListAsync(p);
}
