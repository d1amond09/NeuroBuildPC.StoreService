using AutoMapper;
using NeuroBuildPC.StoreService.Application.Common.Dtos;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Domain.Aggregates;
using NeuroBuildPC.StoreService.Domain.Common;
using NeuroBuildPC.StoreService.Domain.Common.Constants;
using NeuroBuildPC.StoreService.Domain.Components;

namespace NeuroBuildPC.StoreService.Application.Common.Mappings;

public class MappingProfile : Profile
{
	public MappingProfile()
	{
		CreateMap<PcComponent, ComponentSummaryDto>()
			.Include<Cpu, CpuSummaryDto>()
			.Include<Motherboard, MotherboardSummaryDto>()
			.Include<Gpu, GpuSummaryDto>()
			.Include<Ram, RamSummaryDto>()
			.Include<PowerSupply, PowerSupplySummaryDto>()
			.Include<PcCase, PcCaseSummaryDto>()
			.Include<Storage, StorageSummaryDto>()
			.Include<Cooler, CoolerSummaryDto>();

		CreateMap<Cpu, CpuSummaryDto>()
			.ForMember(d => d.SocketName, o => o.MapFrom(s => s.SocketType.Name))
			.ForMember(d => d.ComponentType, opt => opt.MapFrom(_ => ComponentTypes.Cpu));

		CreateMap<Motherboard, MotherboardSummaryDto>()
			.ForMember(d => d.SocketName, o => o.MapFrom(s => s.SocketType.Name))
			.ForMember(d => d.FormFactorName, o => o.MapFrom(s => s.FormFactor.Name))
			.ForMember(d => d.ComponentType, opt => opt.MapFrom(_ => ComponentTypes.Motherboard));

		CreateMap<Gpu, GpuSummaryDto>()
			.ForMember(d => d.ComponentType, opt => opt.MapFrom(_ => ComponentTypes.Gpu));

		CreateMap<Ram, RamSummaryDto>()
			.ForMember(d => d.MemoryTypeName, o => o.MapFrom(s => s.MemoryType.Name))
			.ForMember(d => d.ComponentType, opt => opt.MapFrom(_ => ComponentTypes.Ram));

		CreateMap<PowerSupply, PowerSupplySummaryDto>()
			.ForMember(d => d.ComponentType, opt => opt.MapFrom(_ => ComponentTypes.Psu));

		CreateMap<PcCase, PcCaseSummaryDto>()
			.ForMember(d => d.MaxMotherboardSizeName, o => o.MapFrom(s => s.MaxMotherboardSize.Name))
			.ForMember(d => d.ComponentType, opt => opt.MapFrom(_ => ComponentTypes.Case));

		CreateMap<Storage, StorageSummaryDto>()
			.ForMember(d => d.StorageTypeName, o => o.MapFrom(s => s.StorageType.Name))
			.ForMember(d => d.ComponentType, opt => opt.MapFrom(_ => ComponentTypes.Storage));

		CreateMap<Cooler, CoolerSummaryDto>()
			.ForMember(d => d.CoolerTypeName, o => o.MapFrom(s => s.CoolerType.Name))
			.ForMember(d => d.ComponentType, opt => opt.MapFrom(_ => ComponentTypes.Cooler));

		CreateMap<PcComponent, ComponentDetailsDto>()
			.ForMember(d => d.ManufacturerName, o => o.MapFrom(s => s.Manufacturer.Name))
			.Include<Cpu, CpuDetailsDto>()
			.Include<Motherboard, MotherboardDetailsDto>()
			.Include<Gpu, GpuDetailsDto>()
			.Include<Ram, RamDetailsDto>()
			.Include<PowerSupply, PowerSupplyDetailsDto>()
			.Include<PcCase, PcCaseDetailsDto>()
			.Include<Storage, StorageDetailsDto>()
			.Include<Cooler, CoolerDetailsDto>();

		CreateMap<Cpu, CpuDetailsDto>()
			.ForMember(d => d.SocketName, o => o.MapFrom(s => s.SocketType.Name))
			.ForMember(d => d.SupportedMemoryName, o => o.MapFrom(s => s.SupportedMemory.Name))
			.ForMember(d => d.ManufacturerName, o => o.MapFrom(s => s.Manufacturer.Name));

		CreateMap<Motherboard, MotherboardDetailsDto>()
			.ForMember(d => d.SocketName, o => o.MapFrom(s => s.SocketType.Name))
			.ForMember(d => d.FormFactorName, o => o.MapFrom(s => s.FormFactor.Name))
			.ForMember(d => d.SupportedMemoryName, o => o.MapFrom(s => s.SupportedMemory.Name))
			.ForMember(d => d.ManufacturerName, o => o.MapFrom(s => s.Manufacturer.Name));

		CreateMap<Gpu, GpuDetailsDto>()
			.ForMember(d => d.ManufacturerName, o => o.MapFrom(s => s.Manufacturer.Name));

		CreateMap<Ram, RamDetailsDto>()
			.ForMember(d => d.MemoryTypeName, o => o.MapFrom(s => s.MemoryType.Name))
			.ForMember(d => d.ManufacturerName, o => o.MapFrom(s => s.Manufacturer.Name));

		CreateMap<PowerSupply, PowerSupplyDetailsDto>()
			.ForMember(d => d.FormFactorName, o => o.MapFrom(s => s.FormFactor.Name))
			.ForMember(d => d.ManufacturerName, o => o.MapFrom(s => s.Manufacturer.Name));

		CreateMap<PcCase, PcCaseDetailsDto>()
			.ForMember(d => d.MaxMotherboardSizeName, o => o.MapFrom(s => s.MaxMotherboardSize.Name))
			.ForMember(d => d.ManufacturerName, o => o.MapFrom(s => s.Manufacturer.Name));

		CreateMap<Storage, StorageDetailsDto>()
			.ForMember(d => d.StorageTypeName, o => o.MapFrom(s => s.StorageType.Name))
			.ForMember(d => d.ManufacturerName, o => o.MapFrom(s => s.Manufacturer.Name));

		CreateMap<Cooler, CoolerDetailsDto>()
			.ForMember(d => d.CoolerTypeName, o => o.MapFrom(s => s.CoolerType.Name))
			.ForMember(d => d.SupportedSockets, o => o.MapFrom(s => s.SupportedSockets.Select(x => x.Name)))
			.ForMember(d => d.ManufacturerName, o => o.MapFrom(s => s.Manufacturer.Name))
			.ForMember(d => d.SupportedSocketIds, o => o.MapFrom(s => s.SupportedSockets.Select(x => x.Id)));

		CreateMap<PcBuild, PcBuildDetailsDto>()
			.ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.BuildName))
			.ForMember(dest => dest.TotalPrice, opt => opt.MapFrom(src => src.CalculateTotalPrice()))
			.ForMember(dest => dest.Storages, opt => opt.MapFrom(src => src.Storages.Select(x => x.Storage)))
			.ForMember(dest => dest.AiCompatibilityScore, opt => opt.MapFrom(src => src.AiCompatibilityScore))
			.ForMember(dest => dest.IsAiChecked, opt => opt.MapFrom(src => src.IsAiChecked));

		CreateMap<PcBuild, PcBuildSummaryDto>()
			.ForMember(d => d.Name, opt => opt.MapFrom(s => s.BuildName))
			.ForMember(d => d.TotalPrice, opt => opt.MapFrom(s => s.CalculateTotalPrice()));
	}
}

