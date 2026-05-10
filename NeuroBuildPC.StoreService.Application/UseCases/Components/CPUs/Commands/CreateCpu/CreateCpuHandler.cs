using AutoMapper;
using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Domain.Components;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.CPUs.Commands.CreateCpu;

public class CreateCpuHandler(IRepositoryManager repository, IMapper mapper) : IRequestHandler<CreateCpuCommand, CpuDto>
{
	public async Task<CpuDto> Handle(CreateCpuCommand request, CancellationToken ct)
	{
		var cpuEntity = mapper.Map<Cpu>(request);

		repository.Cpu.CreateEntity(cpuEntity);
		await repository.SaveAsync();

		return mapper.Map<CpuDto>(cpuEntity);
	}
}
