using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;

namespace NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.RemoveStorageFromBuild;

public class RemoveStorageFromBuildHandler(IRepositoryManager repository)
	: IRequestHandler<RemoveStorageFromBuildCommand, bool>
{
	public async Task<bool> Handle(RemoveStorageFromBuildCommand request, CancellationToken ct)
	{
		var build = await repository.PcBuild.GetBuildAsync(request.BuildId, trackChanges: true);
		if (build == null) return false;

		build.RemoveStorage(request.StorageId);

		await repository.SaveAsync();
		return true;
	}
}
