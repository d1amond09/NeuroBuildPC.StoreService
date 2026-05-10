using AutoMapper;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Application.UseCases.Components.CPUs.Commands.CreateCpu;
using NeuroBuildPC.StoreService.Domain.Components;

namespace NeuroBuildPC.StoreService.Application.Common.Mappings;

public class MappingProfile : Profile
{
	public MappingProfile()
	{
		CreateMap<Cpu, CpuDto>()
			.ForMember(dest => dest.ManufacturerName, opt => opt.MapFrom(src => src.Manufacturer.Name))
			.ForMember(dest => dest.SocketName, opt => opt.MapFrom(src => src.SocketType.Name));

		CreateMap<CreateCpuCommand, Cpu>();
	}
}

