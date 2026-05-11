using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;

namespace NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.DeletePcBuild;

public class DeletePcBuildHandler(IRepositoryManager repository)
	: IRequestHandler<DeletePcBuildCommand, bool>
{
	public async Task<bool> Handle(DeletePcBuildCommand request, CancellationToken ct)
	{
		var build = await repository.PcBuild.GetBuildAsync(request.Id, trackChanges: true);
		if (build == null) return false;

		repository.PcBuild.DeleteBuild(build);
		await repository.SaveAsync();
		return true;
	}
}
