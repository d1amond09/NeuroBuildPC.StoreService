using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.Common.Queries.GetComponentById;

public record GetComponentByIdQuery(Guid Id) : IRequest<ComponentDetailsDto?>;

