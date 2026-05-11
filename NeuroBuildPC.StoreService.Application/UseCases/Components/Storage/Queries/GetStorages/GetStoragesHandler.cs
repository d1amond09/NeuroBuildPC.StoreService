using AutoMapper;
using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.Storage.Queries.GetStorages;

public class GetStoragesHandler(IRepositoryManager repository, IMapper mapper)
	: IRequestHandler<GetStoragesQuery, (IEnumerable<StorageSummaryDto> Items, MetaData MetaData)>
{
	public async Task<(IEnumerable<StorageSummaryDto> Items, MetaData MetaData)> Handle(GetStoragesQuery request, CancellationToken ct)
	{
		var itemsWithMetaData = await repository.Storage.GetAllAsync(request.Parameters, false);
		var dtos = mapper.Map<IEnumerable<StorageSummaryDto>>(itemsWithMetaData.Items);
		return (dtos, itemsWithMetaData.MetaData!);
	}
}
