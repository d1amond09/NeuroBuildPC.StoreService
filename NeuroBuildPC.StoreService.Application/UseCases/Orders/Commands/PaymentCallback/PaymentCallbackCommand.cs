using MediatR;

namespace NeuroBuildPC.StoreService.Application.UseCases.Orders.Commands.PaymentCallback;

public record WebPayCallbackCommand(
	string BatchTimestamp, string CurrencyId, string Amount,
	string PaymentMethod, string OrderId, string SiteOrderId,
	string TransactionId, string PaymentType, string RrCode,
	string Signature) : IRequest<bool>;
