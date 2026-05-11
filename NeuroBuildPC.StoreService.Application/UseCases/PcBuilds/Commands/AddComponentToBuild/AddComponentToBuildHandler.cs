using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Domain.Common;
using NeuroBuildPC.StoreService.Domain.Components;

namespace NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.AddComponentToBuild;

public class AddComponentToBuildHandler(IRepositoryManager repository) : IRequestHandler<AddComponentToBuildCommand, bool>
{
	public async Task<bool> Handle(AddComponentToBuildCommand request, CancellationToken ct)
	{
		var build = await repository.PcBuild.GetBuildAsync(request.BuildId, trackChanges: true);
		var component = await repository.Component.GetByIdAsync(request.ComponentId, trackChanges: true);

		if (build == null || component == null) return false;

		switch (component)
		{
			case Cpu cpu: build.SetCpu(cpu); break;
			case Motherboard mb: build.SetMotherboard(mb); break;
			case Gpu gpu: build.SetGpu(gpu); break;
			case Ram ram: build.SetRam(ram); break;
			case PowerSupply psu: build.SetPowerSupply(psu); break;
			case PcCase pcCase: build.SetCase(pcCase); break;
			case Cooler cooler: build.SetCooler(cooler); break;
			case Storage storage: build.AddStorage(storage); break;
			default: return false;
		}

		await repository.SaveAsync();
		return true;
	}
}

