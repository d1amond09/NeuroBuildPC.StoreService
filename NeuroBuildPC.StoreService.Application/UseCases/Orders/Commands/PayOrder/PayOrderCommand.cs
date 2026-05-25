using MediatR;

namespace NeuroBuildPC.StoreService.Application.UseCases.Orders.Commands.PayOrder;

public record PayOrderCommand(Guid OrderId, Guid UserId, string PaymentMethod) : IRequest<bool>;
