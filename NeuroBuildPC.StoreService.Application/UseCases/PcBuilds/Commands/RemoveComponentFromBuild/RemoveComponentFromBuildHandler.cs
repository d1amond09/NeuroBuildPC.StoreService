using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Domain.Common.Constants;

namespace NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.RemoveComponentFromBuild;

public class RemoveComponentFromBuildHandler(IRepositoryManager repository)
	: IRequestHandler<RemoveComponentFromBuildCommand, bool>
{
	public async Task<bool> Handle(RemoveComponentFromBuildCommand request, CancellationToken ct)
	{
		var build = await repository.PcBuild.GetBuildAsync(request.BuildId, trackChanges: true);
		if (build == null) return false;

		switch (request.ComponentType)
		{
			case ComponentTypes.Cpu: build.RemoveCpu(); break;
			case ComponentTypes.Motherboard: build.RemoveMotherboard(); break;
			case ComponentTypes.Gpu: build.RemoveGpu(); break;
			case ComponentTypes.Ram: build.RemoveRam(); break;
			case ComponentTypes.Psu: build.RemovePowerSupply(); break;
			case ComponentTypes.Case: build.RemoveCase(); break;
			case ComponentTypes.Cooler: build.RemoveCooler(); break;
			case ComponentTypes.Storage:
				if (request.ComponentId.HasValue) build.RemoveStorage(request.ComponentId.Value);
				break;
			default: return false;
		}

		await repository.SaveAsync();
		return true;
	}
}
