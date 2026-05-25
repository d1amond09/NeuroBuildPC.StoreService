using NeuroBuildPC.StoreService.Domain.Aggregates;

namespace NeuroBuildPC.StoreService.Application.Common.Interfaces;

public interface IRepositoryManager
{
	IDictionaryRepository Dictionary { get; }
	IPcComponentRepository Component { get; }
	ICpuRepository Cpu { get; }
	IMotherboardRepository Motherboard { get; }
	IGpuRepository Gpu { get; }
	IRamRepository Ram { get; }
	IPsuRepository Psu { get; }
	ICaseRepository Case { get; }
	IStorageRepository Storage { get; }
	ICoolerRepository Cooler { get; }
	IPcBuildRepository PcBuild { get; }
	IOrderRepository Order { get; }
	IAiConfigurationRepository AiConfiguration { get; }
	Task SaveAsync();
}