using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Infrastructure.Ai.Persistence;
using NeuroBuildPC.StoreService.Infrastructure.Components.Dictionaries.Persistence;
using NeuroBuildPC.StoreService.Infrastructure.Components.Persistence;
using NeuroBuildPC.StoreService.Infrastructure.Orders.Persistence;
using NeuroBuildPC.StoreService.Infrastructure.PCBuild.Persistence;

namespace NeuroBuildPC.StoreService.Infrastructure.Common.Persistence.Repositories;

public class RepositoryManager(AppDbContext db) : IRepositoryManager
{
	private readonly AppDbContext _db = db;
	private readonly Lazy<ICpuRepository> _cpu = new(() => new CpuRepository(db));
	private readonly Lazy<IMotherboardRepository> _motherboard = new(() => new MotherboardRepository(db));
	private readonly Lazy<IGpuRepository> _gpu = new(() => new GpuRepository(db));
	private readonly Lazy<IRamRepository> _ram = new(() => new RamRepository(db));
	private readonly Lazy<IPsuRepository> _psu = new(() => new PsuRepository(db));
	private readonly Lazy<ICaseRepository> _case = new(() => new PcCaseRepository(db));
	private readonly Lazy<IStorageRepository> _storage = new(() => new StorageRepository(db));
	private readonly Lazy<ICoolerRepository> _cooler = new(() => new CoolerRepository(db));
	private readonly Lazy<IPcBuildRepository> _pcBuild = new(() => new PcBuildRepository(db));
	private readonly Lazy<IPcComponentRepository> _component = new(() => new PcComponentRepository(db));
	private readonly Lazy<IDictionaryRepository> _dictionary = new(() => new DictionaryRepository(db));
	private readonly Lazy<IOrderRepository> _order = new(() => new OrderRepository(db));
	private readonly Lazy<IAiConfigurationRepository> _aiConfig = new(() => new AiConfigurationRepository(db));

	public IOrderRepository Order => _order.Value;
	public IAiConfigurationRepository AiConfiguration => _aiConfig.Value;
	public IDictionaryRepository Dictionary => _dictionary.Value;
	public ICpuRepository Cpu => _cpu.Value;
	public IMotherboardRepository Motherboard => _motherboard.Value;
	public IGpuRepository Gpu => _gpu.Value;
	public IRamRepository Ram => _ram.Value;
	public IPsuRepository Psu => _psu.Value;
	public ICaseRepository Case => _case.Value;
	public IStorageRepository Storage => _storage.Value;
	public ICoolerRepository Cooler => _cooler.Value;
	public IPcBuildRepository PcBuild => _pcBuild.Value;
	public IPcComponentRepository Component => _component.Value;
	public async Task SaveAsync() => await _db.SaveChangesAsync();
}
