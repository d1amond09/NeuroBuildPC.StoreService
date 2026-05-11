using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos;

namespace NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Queries.CheckBuildCompatibility;

public record CheckBuildCompatibilityQuery(Guid BuildId) : IRequest<CompatibilityResultDto>;
