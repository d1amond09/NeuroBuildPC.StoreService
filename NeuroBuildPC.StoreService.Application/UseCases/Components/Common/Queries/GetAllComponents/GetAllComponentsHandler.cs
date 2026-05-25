using AutoMapper;
using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.Common.Queries.GetAllComponents;

public class GetAllComponentsHandler(IRepositoryManager repository, IMapper mapper)
	: IRequestHandler<GetAllComponentsQuery, (IEnumerable<ComponentSummaryDto> Items, MetaData MetaData)>
{
	public async Task<(IEnumerable<ComponentSummaryDto> Items, MetaData MetaData)> Handle(GetAllComponentsQuery request, CancellationToken ct)
	{
		var itemsWithMetaData = await repository.Component.GetAllAsync(request.Parameters, false);
		var dtos = mapper.Map<IEnumerable<ComponentSummaryDto>>(itemsWithMetaData.Items);
		return (dtos, itemsWithMetaData.MetaData!);
	}
}
