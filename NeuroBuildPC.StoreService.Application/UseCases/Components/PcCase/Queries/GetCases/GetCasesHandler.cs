using AutoMapper;
using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.PcCase.Queries.GetCases;

public class GetCasesHandler(IRepositoryManager repository, IMapper mapper)
	: IRequestHandler<GetCasesQuery, (IEnumerable<PcCaseSummaryDto> Items, MetaData MetaData)>
{
	public async Task<(IEnumerable<PcCaseSummaryDto> Items, MetaData MetaData)> Handle(GetCasesQuery request, CancellationToken ct)
	{
		var itemsWithMetaData = await repository.Case.GetAllAsync(request.Parameters, false);
		var dtos = mapper.Map<IEnumerable<PcCaseSummaryDto>>(itemsWithMetaData.Items);
		return (dtos, itemsWithMetaData.MetaData!);
	}
}