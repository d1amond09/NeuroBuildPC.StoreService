using NeuroBuildPC.StoreService.Domain.Common.Constants;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace NeuroBuildPC.StoreService.Application.Common.Dtos.Components;

public record ComponentSummaryDto
{
	public Guid Id { get; init; }
	public string Name { get; init; } = null!;
	public decimal Price { get; init; }
	public string? ImageUrl { get; init; }
	public string ComponentType { get; init; } = null!;
}

public record CpuSummaryDto : ComponentSummaryDto
{
	public string SocketName { get; init; } = null!;
	public int Cores { get; init; }
}

public record GpuSummaryDto : ComponentSummaryDto
{
	public int VideoMemoryGB { get; init; }
	public int LengthMm { get; init; }
}

public record MotherboardSummaryDto : ComponentSummaryDto
{
	public string SocketName { get; init; } = null!;
	public string FormFactorName { get; init; } = null!;
}


public record RamSummaryDto : ComponentSummaryDto
{
	public string MemoryTypeName { get; init; } = null!;
	public int TotalCapacityGB { get; init; } 
}

public record PowerSupplySummaryDto : ComponentSummaryDto
{
	public int Wattage { get; init; } 
	public string EfficiencyRating { get; init; } = null!;
}

public record PcCaseSummaryDto : ComponentSummaryDto
{
	public string MaxMotherboardSizeName { get; init; } = null!;
}

public record StorageSummaryDto : ComponentSummaryDto
{
	public int CapacityGB { get; init; }
	public string StorageTypeName { get; init; } = null!;
}

public record CoolerSummaryDto : ComponentSummaryDto
{
	public int MaxCoolingTdpW { get; init; }
	public string CoolerTypeName { get; init; } = null!;
}

[JsonPolymorphic(TypeDiscriminatorPropertyName = "componentType")]
[JsonDerivedType(typeof(CreateCpuDto), ComponentTypes.Cpu)]
[JsonDerivedType(typeof(CreateMotherboardDto), ComponentTypes.Motherboard)]
[JsonDerivedType(typeof(CreateGpuDto), ComponentTypes.Gpu)]
[JsonDerivedType(typeof(CreateRamDto), ComponentTypes.Ram)]
[JsonDerivedType(typeof(CreatePowerSupplyDto), ComponentTypes.Psu)]
[JsonDerivedType(typeof(CreatePcCaseDto), ComponentTypes.Case)]
[JsonDerivedType(typeof(CreateStorageDto), ComponentTypes.Storage)]
[JsonDerivedType(typeof(CreateCoolerDto), ComponentTypes.Cooler)]
public abstract record CreateComponentBaseDto
{
	[Required][MaxLength(200)] public string Name { get; init; } = null!;
	[Required] public Guid ManufacturerId { get; init; }
	[Range(0, double.MaxValue)] public decimal Price { get; init; }
	public string? ImageUrl { get; init; }
	public int StockQuantity { get; init; }
	public Dictionary<string, string> AdditionalSpecifications { get; init; } = new();
}

public record CreateCpuDto : CreateComponentBaseDto
{
	[Required] public Guid SocketTypeId { get; init; }
	[Required] public Guid SupportedMemoryId { get; init; }
	[Range(1, 128)] public int Cores { get; init; }
	[Range(1, 256)] public int Threads { get; init; }
	[Range(0.1, 10.0)] public decimal BaseClockGhz { get; init; }
	[Range(5, 500)] public int TdpWattage { get; init; }
	public bool HasIntegratedGraphics { get; init; }
}

public record CreateMotherboardDto : CreateComponentBaseDto
{
	[Required] public Guid SocketTypeId { get; init; }
	[Required] public Guid FormFactorId { get; init; }
	[Required] public Guid SupportedMemoryId { get; init; }
	[Required] public string Chipset { get; init; } = null!;
	[Range(1, 16)] public int MemorySlots { get; init; }
	[Range(1, 1024)] public int MaxMemoryCapacityGB { get; init; }
	[Range(0, 10)] public int M2Slots { get; init; }
}

public record CreateGpuDto : CreateComponentBaseDto
{
	[Required] public string GpuChipset { get; init; } = null!;
	[Range(1, 48)] public int VideoMemoryGB { get; init; }
	[Range(100, 500)] public int LengthMm { get; init; }
	[Range(10, 1000)] public int TdpWattage { get; init; }
	[Range(100, 2000)] public int RecommendedPsuWattage { get; init; }
}

public record CreateRamDto : CreateComponentBaseDto
{
	[Required] public Guid MemoryTypeId { get; init; }
	[Range(1, 256)] public int TotalCapacityGB { get; init; }
	[Range(1, 8)] public int ModulesCount { get; init; }
	[Range(1000, 10000)] public int SpeedMHz { get; init; }
	[Range(10, 50)] public int CasLatency { get; init; }
}

public record CreatePowerSupplyDto : CreateComponentBaseDto
{
	[Required] public Guid FormFactorId { get; init; }
	[Range(100, 2500)] public int Wattage { get; init; }
	[Required] public string EfficiencyRating { get; init; } = null!;
	public bool IsModular { get; init; }
}

public record CreatePcCaseDto : CreateComponentBaseDto
{
	[Required] public Guid MaxMotherboardSizeId { get; init; }
	[Range(100, 600)] public int MaxGpuLengthMm { get; init; }
	[Range(50, 300)] public int MaxCpuCoolerHeightMm { get; init; }
}

public record CreateStorageDto : CreateComponentBaseDto
{
	[Required] public Guid StorageTypeId { get; init; }
	[Range(10, 100000)] public int CapacityGB { get; init; }
	[Range(50, 15000)] public int ReadSpeedMBps { get; init; }
}

public record CreateCoolerDto : CreateComponentBaseDto
{
	[Required] public Guid CoolerTypeId { get; init; }
	[Range(10, 1000)] public int MaxCoolingTdpW { get; init; }
	[Range(10, 300)] public int HeightMm { get; init; }
	public List<Guid> SupportedSocketIds { get; init; } = new(); 
}


[JsonPolymorphic(TypeDiscriminatorPropertyName = "componentType")]
[JsonDerivedType(typeof(UpdateCpuDto), ComponentTypes.Cpu)]
[JsonDerivedType(typeof(UpdateMotherboardDto), ComponentTypes.Motherboard)]
[JsonDerivedType(typeof(UpdateGpuDto), ComponentTypes.Gpu)]
[JsonDerivedType(typeof(UpdateRamDto), ComponentTypes.Ram)]
[JsonDerivedType(typeof(UpdatePowerSupplyDto), ComponentTypes.Psu)]
[JsonDerivedType(typeof(UpdatePcCaseDto), ComponentTypes.Case)]
[JsonDerivedType(typeof(UpdateStorageDto), ComponentTypes.Storage)]
[JsonDerivedType(typeof(UpdateCoolerDto), ComponentTypes.Cooler)]
public abstract record UpdateComponentBaseDto
{
	[Required][MaxLength(200)] public string Name { get; init; } = null!;
	[Required] public Guid ManufacturerId { get; init; }
	[Range(0, double.MaxValue)] public decimal Price { get; init; }
	public string? ImageUrl { get; init; }
	public int StockQuantity { get; init; }
	public bool IsActive { get; init; }
	public Dictionary<string, string> AdditionalSpecifications { get; init; } = new();
}

public record UpdateCpuDto : UpdateComponentBaseDto
{
	[Required] public Guid SocketTypeId { get; init; }
	[Required] public Guid SupportedMemoryId { get; init; }
	[Range(1, 128)] public int Cores { get; init; }
	[Range(1, 256)] public int Threads { get; init; }
	[Range(0.1, 10.0)] public decimal BaseClockGhz { get; init; }
	[Range(5, 500)] public int TdpWattage { get; init; }
	public bool HasIntegratedGraphics { get; init; }
}

public record UpdateMotherboardDto : UpdateComponentBaseDto
{
	[Required] public Guid SocketTypeId { get; init; }
	[Required] public Guid FormFactorId { get; init; }
	[Required] public Guid SupportedMemoryId { get; init; }
	[Required] public string Chipset { get; init; } = null!;
	[Range(1, 16)] public int MemorySlots { get; init; }
	[Range(1, 1024)] public int MaxMemoryCapacityGB { get; init; }
	[Range(0, 10)] public int M2Slots { get; init; }
}

public record UpdateGpuDto : UpdateComponentBaseDto
{
	[Required] public string GpuChipset { get; init; } = null!;
	[Range(1, 48)] public int VideoMemoryGB { get; init; }
	[Range(100, 500)] public int LengthMm { get; init; }
	[Range(10, 1000)] public int TdpWattage { get; init; }
	[Range(100, 2000)] public int RecommendedPsuWattage { get; init; }
}

public record UpdateRamDto : UpdateComponentBaseDto
{
	[Required] public Guid MemoryTypeId { get; init; }
	[Range(1, 256)] public int TotalCapacityGB { get; init; }
	[Range(1, 8)] public int ModulesCount { get; init; }
	[Range(1000, 10000)] public int SpeedMHz { get; init; }
	[Range(10, 50)] public int CasLatency { get; init; }
}

public record UpdatePowerSupplyDto : UpdateComponentBaseDto
{
	[Required] public Guid FormFactorId { get; init; }
	[Range(100, 2500)] public int Wattage { get; init; }
	[Required] public string EfficiencyRating { get; init; } = null!;
	public bool IsModular { get; init; }
}

public record UpdatePcCaseDto : UpdateComponentBaseDto
{
	[Required] public Guid MaxMotherboardSizeId { get; init; }
	[Range(100, 600)] public int MaxGpuLengthMm { get; init; }
	[Range(50, 300)] public int MaxCpuCoolerHeightMm { get; init; }
}

public record UpdateStorageDto : UpdateComponentBaseDto
{
	[Required] public Guid StorageTypeId { get; init; }
	[Range(10, 100000)] public int CapacityGB { get; init; }
	[Range(50, 15000)] public int ReadSpeedMBps { get; init; }
}

public record UpdateCoolerDto : UpdateComponentBaseDto
{
	[Required] public Guid CoolerTypeId { get; init; }
	[Range(10, 1000)] public int MaxCoolingTdpW { get; init; }
	[Range(10, 300)] public int HeightMm { get; init; }
	public List<Guid> SupportedSocketIds { get; init; } = new(); 
}

public record ComponentDetailsDto
{
	public Guid Id { get; init; }
	public string Name { get; init; } = null!;
	public string ManufacturerName { get; init; } = null!;
	public decimal Price { get; init; }
	public string? ImageUrl { get; init; }
	public virtual string ComponentType { get; init; } 
	public int StockQuantity { get; init; }
	public bool IsActive { get; init; }
	public Dictionary<string, string> AdditionalSpecifications { get; init; } = new();
}

public record CpuDetailsDto : ComponentDetailsDto
{
	public override string ComponentType => ComponentTypes.Cpu;
	public string SocketName { get; init; } = null!;
	public string SupportedMemoryName { get; init; } = null!;
	public int Cores { get; init; }
	public int Threads { get; init; }
	public decimal BaseClockGhz { get; init; }
	public int TdpWattage { get; init; }
	public bool HasIntegratedGraphics { get; init; }
}

public record MotherboardDetailsDto : ComponentDetailsDto
{
	public override string ComponentType => ComponentTypes.Motherboard;
	public string SocketName { get; init; } = null!;
	public string FormFactorName { get; init; } = null!;
	public string SupportedMemoryName { get; init; } = null!;
	public string Chipset { get; init; } = null!;
	public int MemorySlots { get; init; }
	public int MaxMemoryCapacityGB { get; init; }
	public int M2Slots { get; init; }
}

public record GpuDetailsDto : ComponentDetailsDto
{
	public override string ComponentType => ComponentTypes.Gpu;
	public string GpuChipset { get; init; } = null!;
	public int VideoMemoryGB { get; init; }
	public int LengthMm { get; init; }
	public int TdpWattage { get; init; }
	public int RecommendedPsuWattage { get; init; }
}

public record RamDetailsDto : ComponentDetailsDto
{
	public override string ComponentType => ComponentTypes.Ram;
	public string MemoryTypeName { get; init; } = null!;
	public int TotalCapacityGB { get; init; }
	public int ModulesCount { get; init; }
	public int SpeedMHz { get; init; }
	public int CasLatency { get; init; }
}

public record PowerSupplyDetailsDto : ComponentDetailsDto
{
	public override string ComponentType => ComponentTypes.Psu;
	public string FormFactorName { get; init; } = null!;
	public int Wattage { get; init; }
	public string EfficiencyRating { get; init; } = null!;
	public bool IsModular { get; init; }
}

public record PcCaseDetailsDto : ComponentDetailsDto
{
	public override string ComponentType => ComponentTypes.Case;
	public string MaxMotherboardSizeName { get; init; } = null!;
	public int MaxGpuLengthMm { get; init; }
	public int MaxCpuCoolerHeightMm { get; init; }
}

public record StorageDetailsDto : ComponentDetailsDto
{
	public override string ComponentType => ComponentTypes.Storage;
	public string StorageTypeName { get; init; } = null!;
	public int CapacityGB { get; init; }
	public int ReadSpeedMBps { get; init; }
}

public record CoolerDetailsDto : ComponentDetailsDto
{
	public override string ComponentType => ComponentTypes.Cooler;
	public string CoolerTypeName { get; init; } = null!;
	public int MaxCoolingTdpW { get; init; }
	public int HeightMm { get; init; }
	public List<string> SupportedSockets { get; init; } = new();
	public List<Guid> SupportedSocketIds { get; init; } = new(); 
}