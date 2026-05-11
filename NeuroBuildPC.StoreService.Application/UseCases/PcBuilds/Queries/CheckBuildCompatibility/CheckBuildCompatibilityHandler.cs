using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;

namespace NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Queries.CheckBuildCompatibility;

public class CheckBuildCompatibilityHandler(
	IRepositoryManager repository,
	ICompatibilityAiService aiService) : IRequestHandler<CheckBuildCompatibilityQuery, CompatibilityResultDto>
{
	public async Task<CompatibilityResultDto> Handle(CheckBuildCompatibilityQuery request, CancellationToken ct)
	{
		var build = await repository.PcBuild.GetBuildAsync(request.BuildId, trackChanges: false) 
			?? throw new KeyNotFoundException("Сборка не найдена");

		return await aiService.AnalyzeBuildAsync(build, ct);
	}
}
