using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;

namespace NeuroBuildPC.StoreService.Application.Common.Dtos;

public record PcBuildSummaryDto
{
	public Guid Id { get; init; }
	public string Name { get; init; } = null!;
	public Guid UserId { get; init; }
	public DateTime CreatedAt { get; init; }
	public decimal TotalPrice { get; init; }
}

public record PcBuildDetailsDto
{
	public Guid Id { get; init; }
	public string Name { get; init; } = null!;
	public Guid UserId { get; init; }
	public decimal TotalPrice { get; init; }
	public double? AiCompatibilityScore { get; private set; }
	public bool IsAiChecked { get; private set; }
	public DateTime CreatedAt { get; init; }
	public CpuSummaryDto? SelectedCpu { get; init; }
	public MotherboardSummaryDto? SelectedMotherboard { get; init; }
	public GpuSummaryDto? SelectedGpu { get; init; }
	public RamSummaryDto? SelectedRam { get; init; }
	public PowerSupplySummaryDto? SelectedPsu { get; init; }
	public PcCaseSummaryDto? SelectedCase { get; init; }
	public CoolerSummaryDto? SelectedCooler { get; init; }
	public List<StorageSummaryDto> Storages { get; init; }
}

public record CreatePcBuildDto(string Name, Guid UserId);

public record UpdatePcBuildDto(string Name);
