using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos;

namespace NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Queries.GetPcBuildById;

public record GetPcBuildByIdQuery(Guid Id) : IRequest<PcBuildDetailsDto?>;