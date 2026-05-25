namespace NeuroBuildPC.StoreService.Infrastructure.Common.Configurations;

public class WebPaySettings
{
	public string StoreId { get; set; } = string.Empty;
	public string SecretKey { get; set; } = string.Empty;
	public string ApiUrl { get; set; } = "https://securesandbox.webpay.by/api/v1/payment";
	public int IsTest { get; set; } = 1;
	public string ReturnUrlSuccess { get; set; } = "http://localhost:5173/payment/success";
	public string CancelReturnUrl { get; set; } = "http://localhost:5173/payment/fail";
	public string NotifyUrl { get; set; } = "https://your-api-domain.com/api/orders/webpay-callback";
}
