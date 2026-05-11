using AutoMapper;
using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.Ram.Queries.GetRams;

public class GetRamsHandler(IRepositoryManager repository, IMapper mapper)
	: IRequestHandler<GetRamsQuery, (IEnumerable<RamSummaryDto> Items, MetaData MetaData)>
{
	public async Task<(IEnumerable<RamSummaryDto> Items, MetaData MetaData)> Handle(GetRamsQuery request, CancellationToken ct)
	{
		var itemsWithMetaData = await repository.Ram.GetAllAsync(request.Parameters, false);
		var dtos = mapper.Map<IEnumerable<RamSummaryDto>>(itemsWithMetaData.Items);
		return (dtos, itemsWithMetaData.MetaData!);
	}
}