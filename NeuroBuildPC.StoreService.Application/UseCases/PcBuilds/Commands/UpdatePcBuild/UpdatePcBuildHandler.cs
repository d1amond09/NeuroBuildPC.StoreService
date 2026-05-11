using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;

namespace NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.UpdatePcBuild;

public class UpdatePcBuildHandler(IRepositoryManager repository)
	: IRequestHandler<UpdatePcBuildCommand, bool>
{
	public async Task<bool> Handle(UpdatePcBuildCommand request, CancellationToken ct)
	{
		var build = await repository.PcBuild.GetBuildAsync(request.Id, trackChanges: true);
		if (build == null) return false;

		build.RenameBuild(request.Name);
		await repository.SaveAsync();
		return true;
	}
}