using AutoMapper;
using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;

namespace NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Queries.GetPcBuildById;

public class GetPcBuildByIdHandler(IRepositoryManager repository, IMapper mapper)
	: IRequestHandler<GetPcBuildByIdQuery, PcBuildDetailsDto?>
{
	public async Task<PcBuildDetailsDto?> Handle(GetPcBuildByIdQuery request, CancellationToken ct)
	{
		var build = await repository.PcBuild.GetBuildAsync(request.Id, trackChanges: true);
		return build == null ? null : mapper.Map<PcBuildDetailsDto>(build);
	}
}