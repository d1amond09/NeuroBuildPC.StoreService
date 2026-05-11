using AutoMapper;
using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.Cooler.Queries.GetCoolers;

public class GetCoolersHandler(IRepositoryManager repository, IMapper mapper)
	: IRequestHandler<GetCoolersQuery, (IEnumerable<CoolerSummaryDto> Items, MetaData MetaData)>
{
	public async Task<(IEnumerable<CoolerSummaryDto> Items, MetaData MetaData)> Handle(GetCoolersQuery request, CancellationToken ct)
	{
		var itemsWithMetaData = await repository.Cooler.GetAllAsync(request.Parameters, false);
		var dtos = mapper.Map<IEnumerable<CoolerSummaryDto>>(itemsWithMetaData.Items);
		return (dtos, itemsWithMetaData.MetaData!);
	}
}

