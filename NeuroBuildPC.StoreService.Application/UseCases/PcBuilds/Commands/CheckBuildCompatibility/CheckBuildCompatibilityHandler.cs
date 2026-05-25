using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;

namespace NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.CheckBuildCompatibility;

public class CheckBuildCompatibilityHandler(
	IRepositoryManager repository,
	ICompatibilityAiService aiService) : IRequestHandler<CheckBuildCompatibilityCommand, CompatibilityResultDto>
{
	public async Task<CompatibilityResultDto> Handle(CheckBuildCompatibilityCommand request, CancellationToken ct)
	{
		var build = await repository.PcBuild.GetBuildAsync(request.BuildId, true);
		var result = await aiService.AnalyzeBuildAsync(build, ct);

		build.UpdateAiScore(result.CompatibilityScore);
		await repository.SaveAsync();

		return result;
	}
}
