using MediatR;

namespace NeuroBuildPC.StoreService.Application.UseCases.Orders.Commands.InitPayment;

public record InitPaymentCommand(Guid OrderId) : IRequest<string?>;
