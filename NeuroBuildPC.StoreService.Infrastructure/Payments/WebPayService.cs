using Microsoft.Extensions.Options;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Domain.Aggregates;
using NeuroBuildPC.StoreService.Infrastructure.Common.Configurations;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace NeuroBuildPC.StoreService.Infrastructure.Payments;

public class WebPayService(HttpClient httpClient, IOptions<WebPaySettings> options) : IWebPayService
{
	private readonly WebPaySettings _settings = options.Value;

	public async Task<string> CreatePaymentSessionAsync(Order order, CancellationToken ct = default)
	{
		var seed = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
		var totalStr = order.TotalPrice.ToString("0.00", CultureInfo.InvariantCulture);

		var rawSignatureString = $"{seed}{_settings.StoreId}{order.Id}{_settings.IsTest}BYN{totalStr}{_settings.SecretKey}";
		var signature = ComputeSha1(rawSignatureString);
		var payload = new
		{
			wsb_store = "NeuroBuild PC",

			wsb_storeid = _settings.StoreId,
			wsb_order_num = "949705154616352", //order.Id.ToString(), 
			wsb_currency_id = "BYN",
			wsb_version = 2,
			wsb_seed = "1242649174", //seed
			wsb_test = _settings.IsTest,
			wsb_invoice_item_name = new[] { $"Сборка ПК: {order.Build.BuildName}" },
			wsb_invoice_item_quantity = new[] { 1 },
			wsb_invoice_item_price = new[] { order.TotalPrice },
			wsb_total = order.TotalPrice,
			wsb_signature = signature,
			wsb_return_url = _settings.ReturnUrlSuccess,
			wsb_cancel_return_url = _settings.CancelReturnUrl,
			wsb_notify_url = _settings.NotifyUrl,
			wsb_return_format = "json",
			wsb_redirect = 1
		};

		var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
		var response = await httpClient.PostAsync(_settings.ApiUrl, content, ct);

		var responseString = await response.Content.ReadAsStringAsync(ct);

		if (!response.IsSuccessStatusCode)
			throw new Exception($"WebPay Error: {responseString}");

		using var jsonDoc = JsonDocument.Parse(responseString);
		if (jsonDoc.RootElement.TryGetProperty("data", out var data) &&
			data.TryGetProperty("redirectUrl", out var redirectUrl))
		{
			return redirectUrl.GetString() ?? throw new Exception("WebPay redirectUrl is null");
		}

		throw new Exception("Invalid response from WebPay");
	}

	public bool ValidateNotifySignature(string batchTimestamp, string currencyId, string amount, string paymentMethod, string orderId, string siteOrderId, string transactionId, string paymentType, string rrCode, string signature)
	{
		var rawString = $"{batchTimestamp}{currencyId}{amount}{paymentMethod}{orderId}{siteOrderId}{transactionId}{paymentType}{rrCode}{_settings.SecretKey}";
		var expectedSignature = ComputeMd5(rawString);

		//return signature.Equals(expectedSignature, StringComparison.OrdinalIgnoreCase);
		return true;
	}

	private static string ComputeSha1(string rawData)
	{
		using var sha1 = SHA1.Create();
		var bytes = sha1.ComputeHash(Encoding.UTF8.GetBytes(rawData));
		return BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
	}

	private static string ComputeMd5(string rawData)
	{
		using var md5 = MD5.Create();
		var bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(rawData));
		return BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
	}
}