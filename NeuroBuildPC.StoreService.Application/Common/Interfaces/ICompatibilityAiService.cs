using NeuroBuildPC.StoreService.Application.Common.Dtos;
using NeuroBuildPC.StoreService.Domain.Aggregates;

namespace NeuroBuildPC.StoreService.Application.Common.Interfaces;

public interface ICompatibilityAiService
{
	Task<CompatibilityResultDto> AnalyzeBuildAsync(PcBuild build, CancellationToken ct = default);
}
