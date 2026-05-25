using MediatR;

namespace NeuroBuildPC.StoreService.Application.UseCases.Orders.Commands.DeleteOrder;

public record DeleteOrderCommand(Guid OrderId) : IRequest<bool>;
