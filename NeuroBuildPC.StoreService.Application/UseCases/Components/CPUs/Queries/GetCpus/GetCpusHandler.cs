using AutoMapper;
using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.CPUs.Queries.GetCpus;

public class GetCpusHandler(IRepositoryManager repository, IMapper mapper)
	: IRequestHandler<GetCpusQuery, (IEnumerable<CpuSummaryDto> Items, MetaData MetaData)>
{
	public async Task<(IEnumerable<CpuSummaryDto> Items, MetaData MetaData)> Handle(GetCpusQuery request, CancellationToken ct)
	{
		var itemsWithMetaData = await repository.Cpu.GetAllAsync(request.Parameters, false);
		var dtos = mapper.Map<IEnumerable<CpuSummaryDto>>(itemsWithMetaData.Items);
		return (dtos, itemsWithMetaData.MetaData!);
	}
}
