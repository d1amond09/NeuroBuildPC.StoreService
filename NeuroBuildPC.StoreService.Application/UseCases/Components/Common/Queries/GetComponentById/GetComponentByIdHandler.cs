using AutoMapper;
using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.Common.Queries.GetComponentById;

public class GetComponentByIdHandler(IRepositoryManager repository, IMapper mapper)
	: IRequestHandler<GetComponentByIdQuery, ComponentDetailsDto?>
{
	public async Task<ComponentDetailsDto?> Handle(GetComponentByIdQuery request, CancellationToken ct)
	{
		var component = await repository.Component.GetByIdAsync(request.Id, trackChanges: true);
		return component == null ? null : mapper.Map<ComponentDetailsDto>(component);
	}
}
