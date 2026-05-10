using NeuroBuildPC.StoreService.Domain.Common.Constants;

namespace NeuroBuildPC.StoreService.Application.Common.Dtos.Components;

public record CpuDto(Guid Id, string Name, string ManufacturerName, decimal Price, string ImageUrl,	string SocketName, int Cores, int Threads, int TdpWattage) 
	: ComponentDto(Id, Name, ManufacturerName, Price, ImageUrl, ComponentTypes.Cpu);

