using MediatR;

namespace NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.RemoveStorageFromBuild;

public record RemoveStorageFromBuildCommand(Guid BuildId, Guid StorageId) : IRequest<bool>;
