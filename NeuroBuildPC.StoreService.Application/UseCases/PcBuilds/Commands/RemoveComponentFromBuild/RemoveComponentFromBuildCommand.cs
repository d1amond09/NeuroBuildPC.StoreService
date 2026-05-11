using MediatR;

namespace NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.RemoveComponentFromBuild;

public record RemoveComponentFromBuildCommand(Guid BuildId, string ComponentType) : IRequest<bool>;
