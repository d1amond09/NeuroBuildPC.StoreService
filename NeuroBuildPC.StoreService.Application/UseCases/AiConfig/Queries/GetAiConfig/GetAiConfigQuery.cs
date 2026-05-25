using MediatR;
using NeuroBuildPC.StoreService.Domain.Aggregates;

namespace NeuroBuildPC.StoreService.Application.UseCases.AiConfig.Queries.GetAiConfig;

public record GetAiConfigQuery() : IRequest<AiConfiguration?>;
