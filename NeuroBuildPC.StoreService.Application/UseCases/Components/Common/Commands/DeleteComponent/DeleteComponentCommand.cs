using MediatR;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.Common.Commands.DeleteComponent;

public record DeleteComponentCommand(Guid Id) : IRequest<bool>;