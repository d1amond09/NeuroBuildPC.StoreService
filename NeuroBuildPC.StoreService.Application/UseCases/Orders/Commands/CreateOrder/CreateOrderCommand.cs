using MediatR;
using NeuroBuildPC.StoreService.Domain.Aggregates;

namespace NeuroBuildPC.StoreService.Application.UseCases.Orders.Commands.CreateOrder;

public record CreateOrderCommand(Guid UserId, Guid BuildId) : IRequest<Order>;
