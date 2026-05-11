using AutoMapper;
using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.PowerSupply.Queries.GetPowerSupplies;

public class GetPowerSuppliesHandler(IRepositoryManager repository, IMapper mapper)
	: IRequestHandler<GetPowerSuppliesQuery, (IEnumerable<PowerSupplySummaryDto> Items, MetaData MetaData)>
{
	public async Task<(IEnumerable<PowerSupplySummaryDto> Items, MetaData MetaData)> Handle(GetPowerSuppliesQuery request, CancellationToken ct)
	{
		var itemsWithMetaData = await repository.Psu.GetAllAsync(request.Parameters, false);
		var dtos = mapper.Map<IEnumerable<PowerSupplySummaryDto>>(itemsWithMetaData.Items);
		return (dtos, itemsWithMetaData.MetaData!);
	}
}