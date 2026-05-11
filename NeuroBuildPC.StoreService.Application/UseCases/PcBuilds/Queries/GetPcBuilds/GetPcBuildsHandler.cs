using AutoMapper;
using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures;

namespace NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Queries.GetPcBuilds;

public class GetPcBuildsHandler(IRepositoryManager repository, IMapper mapper)
	: IRequestHandler<GetPcBuildsQuery, (IEnumerable<PcBuildSummaryDto> Items, MetaData MetaData)>
{
	public async Task<(IEnumerable<PcBuildSummaryDto> Items, MetaData MetaData)> Handle(GetPcBuildsQuery request, CancellationToken ct)
	{
		var buildsPaged = await repository.PcBuild.GetBuildsAsync(request.Parameters, false);
		var dtos = mapper.Map<IEnumerable<PcBuildSummaryDto>>(buildsPaged.Items);

		return (dtos, buildsPaged.MetaData!);
	}
}
