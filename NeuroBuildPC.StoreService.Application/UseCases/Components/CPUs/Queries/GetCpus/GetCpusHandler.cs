using AutoMapper;
using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.CPUs.Queries.GetCpus;

public class GetCpusHandler(IRepositoryManager repository, IMapper mapper)
	: IRequestHandler<GetCpusQuery, (IEnumerable<CpuDto> Items, MetaData MetaData)>
{
	public async Task<(IEnumerable<CpuDto> Items, MetaData MetaData)> Handle(GetCpusQuery request, CancellationToken ct)
	{
		var cpusPaged = await repository.Cpu.GetAllAsync(request.Parameters, trackChanges: false);
		var dtos = mapper.Map<IEnumerable<CpuDto>>(cpusPaged.Items);

		return (dtos, cpusPaged.MetaData);
	}
}
