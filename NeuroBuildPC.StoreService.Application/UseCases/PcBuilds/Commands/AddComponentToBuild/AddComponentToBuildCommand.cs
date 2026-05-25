using MediatR;

namespace NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.AddComponentToBuild;

public record AddComponentToBuildCommand(Guid BuildId, Guid ComponentId) : IRequest<bool>;
