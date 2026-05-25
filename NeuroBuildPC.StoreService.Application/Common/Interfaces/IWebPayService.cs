using NeuroBuildPC.StoreService.Domain.Aggregates;

namespace NeuroBuildPC.StoreService.Application.Common.Interfaces;

public interface IWebPayService
{
	Task<string> CreatePaymentSessionAsync(Order order, CancellationToken ct = default);
	bool ValidateNotifySignature(string batchTimestamp, string currencyId, string amount, string paymentMethod, string orderId, string siteOrderId, string transactionId, string paymentType, string rrCode, string signature);
}
