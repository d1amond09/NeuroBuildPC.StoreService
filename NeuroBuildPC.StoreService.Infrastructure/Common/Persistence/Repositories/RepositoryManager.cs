using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Infrastructure.Components.Persistence;
using NeuroBuildPC.StoreService.Infrastructure.PCBuild.Persistence;

namespace NeuroBuildPC.StoreService.Infrastructure.Common.Persistence.Repositories;

public class RepositoryManager : IRepositoryManager
{
	private readonly AppDbContext _db;
	private readonly Lazy<ICpuRepository> _cpu;
	private readonly Lazy<IMotherboardRepository> _motherboard;
	private readonly Lazy<IGpuRepository> _gpu;
	private readonly Lazy<IRamRepository> _ram;
	private readonly Lazy<IPsuRepository> _psu;
	private readonly Lazy<ICaseRepository> _case;
	private readonly Lazy<IStorageRepository> _storage;
	private readonly Lazy<ICoolerRepository> _cooler;
	private readonly Lazy<IPcBuildRepository> _pcBuild;

	public RepositoryManager(AppDbContext db)
	{
		_db = db;
		_cpu = new Lazy<ICpuRepository>(() => new CpuRepository(_db));
		_motherboard = new Lazy<IMotherboardRepository>(() => new MotherboardRepository(_db));
		_gpu = new Lazy<IGpuRepository>(() => new GpuRepository(_db));
		_ram = new Lazy<IRamRepository>(() => new RamRepository(_db));
		_psu = new Lazy<IPsuRepository>(() => new PsuRepository(_db));
		_case = new Lazy<ICaseRepository>(() => new PcCaseRepository(_db));
		_storage = new Lazy<IStorageRepository>(() => new StorageRepository(_db));
		_cooler = new Lazy<ICoolerRepository>(() => new CoolerRepository(_db));
		_pcBuild = new Lazy<IPcBuildRepository>(() => new PcBuildRepository(_db));
	}

	public ICpuRepository Cpu => _cpu.Value;
	public IMotherboardRepository Motherboard => _motherboard.Value;
	public IGpuRepository Gpu => _gpu.Value;
	public IRamRepository Ram => _ram.Value;
	public IPsuRepository Psu => _psu.Value;
	public ICaseRepository Case => _case.Value;
	public IStorageRepository Storage => _storage.Value;
	public ICoolerRepository Cooler => _cooler.Value;
	public IPcBuildRepository PcBuild => _pcBuild.Value;

	public async Task SaveAsync() => await _db.SaveChangesAsync();
}
