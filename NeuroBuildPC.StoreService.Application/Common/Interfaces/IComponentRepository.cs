using NeuroBuildPC.StoreService.Application.Common.RequestFeatures;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;
using NeuroBuildPC.StoreService.Domain.Common;
using NeuroBuildPC.StoreService.Domain.Components;

namespace NeuroBuildPC.StoreService.Application.Common.Interfaces;

public interface IComponentRepository<T, P> where T : PcComponent where P : ComponentParameters
{
	Task<PagedList<T>> GetAllAsync(P parameters, bool trackChanges);
	Task<T?> GetByIdAsync(Guid id, bool trackChanges);
	void CreateEntity(T entity);
	void DeleteEntity(T entity);
}

public interface ICpuRepository : IComponentRepository<Cpu, CpuParameters> { }
public interface IMotherboardRepository : IComponentRepository<Motherboard, MotherboardParameters> { }
public interface IGpuRepository : IComponentRepository<Gpu, GpuParameters> { }
public interface IRamRepository : IComponentRepository<Ram, RamParameters> { }
public interface IPsuRepository : IComponentRepository<PowerSupply, PsuParameters> { }
public interface ICaseRepository : IComponentRepository<PcCase, CaseParameters> { }
public interface IStorageRepository : IComponentRepository<Storage, StorageParameters> { }
public interface ICoolerRepository : IComponentRepository<Cooler, CoolerParameters> { }
