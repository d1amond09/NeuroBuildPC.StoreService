using AutoMapper;
using MediatR;
using NeuroBuildPC.StoreService.Domain.Aggregates;
using NeuroBuildPC.StoreService.Application.Common.Dtos;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;

namespace NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.CreatePcBuild;

public class CreatePcBuildHandler(IRepositoryManager repository, IMapper mapper)
	: IRequestHandler<CreatePcBuildCommand, PcBuildDetailsDto>
{
	public async Task<PcBuildDetailsDto> Handle(CreatePcBuildCommand request, CancellationToken ct)
	{
		var build = new PcBuild(request.UserId, request.Name);
		repository.PcBuild.CreateBuild(build);
		await repository.SaveAsync();

		var buildFromDb = await repository.PcBuild.GetBuildAsync(build.Id, trackChanges: false);
		return mapper.Map<PcBuildDetailsDto>(buildFromDb);
	}
}
