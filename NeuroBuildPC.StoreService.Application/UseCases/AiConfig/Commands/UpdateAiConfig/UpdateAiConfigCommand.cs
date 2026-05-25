using MediatR;
using NeuroBuildPC.StoreService.Domain.Aggregates;

namespace NeuroBuildPC.StoreService.Application.UseCases.AiConfig.Commands.UpdateAiConfig;

public record UpdateAiConfigCommand(string ModelName, string ApiKey) : IRequest<AiConfiguration>;
