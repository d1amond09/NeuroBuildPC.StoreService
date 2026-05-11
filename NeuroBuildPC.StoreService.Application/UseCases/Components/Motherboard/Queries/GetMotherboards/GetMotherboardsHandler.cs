using AutoMapper;
using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.Motherboard.Queries.GetMotherboards;

public class GetMotherboardsHandler(IRepositoryManager repository, IMapper mapper)
	: IRequestHandler<GetMotherboardsQuery, (IEnumerable<MotherboardSummaryDto> Items, MetaData MetaData)>
{
	public async Task<(IEnumerable<MotherboardSummaryDto> Items, MetaData MetaData)> Handle(GetMotherboardsQuery request, CancellationToken ct)
	{
		var itemsWithMetaData = await repository.Motherboard.GetAllAsync(request.Parameters, false);
		var dtos = mapper.Map<IEnumerable<MotherboardSummaryDto>>(itemsWithMetaData.Items);
		return (dtos, itemsWithMetaData.MetaData!);
	}
}