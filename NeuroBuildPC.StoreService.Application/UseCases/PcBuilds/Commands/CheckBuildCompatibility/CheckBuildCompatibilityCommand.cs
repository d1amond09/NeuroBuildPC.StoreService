using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos;

namespace NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.CheckBuildCompatibility;

public record CheckBuildCompatibilityCommand(Guid BuildId) : IRequest<CompatibilityResultDto>;
