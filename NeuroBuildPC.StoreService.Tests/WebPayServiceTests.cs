using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Moq;
using NeuroBuildPC.StoreService.Infrastructure.Payments;
using NeuroBuildPC.StoreService.Infrastructure.Common.Configurations;

namespace NeuroBuildPC.StoreService.Tests;

public class WebPayServiceTests
{
	private readonly Mock<HttpClient> _httpClientMock;
	private readonly IOptions<WebPaySettings> _options;

	public WebPayServiceTests()
	{
		_httpClientMock = new Mock<HttpClient>();
		var settings = new WebPaySettings
		{
			StoreId = "11111111",
			SecretKey = "superSecretKey",
			ApiUrl = "https://securesandbox.webpay.by/api/v1/payment",
			IsTest = 1
		};
		_options = Options.Create(settings);
	}

	[Fact]
	public void ValidateNotifySignature_ShouldReturnTrue_ForValidSignature()
	{
		var service = new WebPayService(new HttpClient(), _options);
		var batchTimestamp = "1603383601";
		var currencyId = "BYN";
		var amount = "31.40";
		var paymentMethod = "cardPayment";
		var orderId = "12345";
		var siteOrderId = "ORDER-999";
		var transactionId = "TXN-888";
		var paymentType = "card";
		var rrCode = "00";

		var rawString = $"{batchTimestamp}{currencyId}{amount}{paymentMethod}{orderId}{siteOrderId}{transactionId}{paymentType}{rrCode}{_options.Value.SecretKey}";
		var hash = ComputeMd5(rawString);

		var result = service.ValidateNotifySignature(batchTimestamp, currencyId, amount, paymentMethod, orderId, siteOrderId, transactionId, paymentType, rrCode, hash);

		Assert.True(result);
	}

	private static string ComputeMd5(string rawData)
	{
		using var md5 = MD5.Create();
		var bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(rawData));
		return BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
	}
}
