using AutoMapper;
using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.Gpu.Queries.GetGpus;

public class GetGpusHandler(IRepositoryManager repository, IMapper mapper)
	: IRequestHandler<GetGpusQuery, (IEnumerable<GpuSummaryDto> Items, MetaData MetaData)>
{
	public async Task<(IEnumerable<GpuSummaryDto> Items, MetaData MetaData)> Handle(GetGpusQuery request, CancellationToken ct)
	{
		var itemsWithMetaData = await repository.Gpu.GetAllAsync(request.Parameters, false);
		var dtos = mapper.Map<IEnumerable<GpuSummaryDto>>(itemsWithMetaData.Items);
		return (dtos, itemsWithMetaData.MetaData!);
	}
}
