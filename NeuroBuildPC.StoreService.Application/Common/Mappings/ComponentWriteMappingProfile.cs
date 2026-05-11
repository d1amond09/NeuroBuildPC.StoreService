using AutoMapper;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Domain.Common;
using NeuroBuildPC.StoreService.Domain.Components;

namespace NeuroBuildPC.StoreService.Application.Common.Mappings;

public class ComponentWriteMappingProfile : Profile
{
	public ComponentWriteMappingProfile()
	{
		CreateMap<CreateComponentBaseDto, PcComponent>()
			.Include<CreateCpuDto, Cpu>()
			.Include<CreateMotherboardDto, Motherboard>()
			.Include<CreateGpuDto, Gpu>()
			.Include<CreateRamDto, Ram>()
			.Include<CreatePowerSupplyDto, PowerSupply>()
			.Include<CreatePcCaseDto, PcCase>()
			.Include<CreateStorageDto, Storage>()
			.Include<CreateCoolerDto, Cooler>();

		CreateMap<CreateCpuDto, Cpu>();
		CreateMap<CreateMotherboardDto, Motherboard>();
		CreateMap<CreateGpuDto, Gpu>();
		CreateMap<CreateRamDto, Ram>();
		CreateMap<CreatePowerSupplyDto, PowerSupply>();
		CreateMap<CreatePcCaseDto, PcCase>();
		CreateMap<CreateStorageDto, Storage>();
		CreateMap<CreateCoolerDto, Cooler>();

		CreateMap<UpdateComponentBaseDto, PcComponent>()
			.Include<UpdateCpuDto, Cpu>()
			.Include<UpdateMotherboardDto, Motherboard>()
			.Include<UpdateGpuDto, Gpu>()
			.Include<UpdateRamDto, Ram>()
			.Include<UpdatePowerSupplyDto, PowerSupply>()
			.Include<UpdatePcCaseDto, PcCase>()
			.Include<UpdateStorageDto, Storage>()
			.Include<UpdateCoolerDto, Cooler>();

		CreateMap<UpdateCpuDto, Cpu>();
		CreateMap<UpdateMotherboardDto, Motherboard>();
		CreateMap<UpdateGpuDto, Gpu>();
		CreateMap<UpdateRamDto, Ram>();
		CreateMap<UpdatePowerSupplyDto, PowerSupply>();
		CreateMap<UpdatePcCaseDto, PcCase>();
		CreateMap<UpdateStorageDto, Storage>();
		CreateMap<UpdateCoolerDto, Cooler>();
	}
}
