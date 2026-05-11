using MediatR;

namespace NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.UpdatePcBuild;

public record UpdatePcBuildCommand(Guid Id, string Name) : IRequest<bool>;
