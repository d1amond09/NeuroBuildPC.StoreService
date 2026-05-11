using MediatR;

namespace NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.DeletePcBuild;

public record DeletePcBuildCommand(Guid Id) : IRequest<bool>;
