using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.CPUs.Queries.GetCpuById;

public record GetCpuByIdQuery(Guid Id) : IRequest<CpuDto>;
