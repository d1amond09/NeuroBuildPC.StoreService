using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Domain.Components;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.CPUs.Commands.AddComponentToBuild;

public class AddComponentToBuildHandler(IRepositoryManager repository) : IRequestHandler<AddComponentToBuildCommand, bool>
{
	public async Task<bool> Handle(AddComponentToBuildCommand request, CancellationToken ct)
	{
		var build = await repository.PcBuild.GetBuildAsync(request.BuildId, trackChanges: true);
		var component = await repository.Cpu.GetByIdAsync(request.ComponentId, trackChanges: false);

		if (build == null || component == null) return false;

		if (component is Cpu cpu)
		{
			build.SetCpu(cpu);
		}

		await repository.SaveAsync();
		return true;
	}
}

