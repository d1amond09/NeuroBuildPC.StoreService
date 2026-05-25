using NeuroBuildPC.StoreService.Domain.Aggregates;

namespace NeuroBuildPC.StoreService.Tests;

public class OrderTests
{
	[Fact]
	public void Constructor_ShouldSetPendingStatusAndNullPaymentMethod()
	{
		var userId = Guid.NewGuid();
		var buildId = Guid.NewGuid();
		var order = new Order(userId, buildId, 1500.00m);

		Assert.Equal(userId, order.UserId);
		Assert.Equal(buildId, order.BuildId);
		Assert.Equal(1500.00m, order.TotalPrice);
		Assert.Equal(OrderStatus.Pending, order.Status);
		Assert.Null(order.PaymentMethod);
		Assert.Null(order.TransactionId);
	}

	[Fact]
	public void Pay_ShouldSetPaidStatusAndPaymentDetails()
	{
		var order = new Order(Guid.NewGuid(), Guid.NewGuid(), 1000.00m);
		order.Pay("TXN-123456", "WebPay (Card)");

		Assert.Equal(OrderStatus.Paid, order.Status);
		Assert.Equal("TXN-123456", order.TransactionId);
		Assert.Equal("WebPay (Card)", order.PaymentMethod);
	}

	[Fact]
	public void UpdateStatus_ShouldUpdateStatusAndMarkAsUpdated()
	{
		var order = new Order(Guid.NewGuid(), Guid.NewGuid(), 1000.00m);
		var adminId = Guid.NewGuid();

		order.UpdateStatus(OrderStatus.Assembling, adminId);

		Assert.Equal(OrderStatus.Assembling, order.Status);
		Assert.Equal(adminId, order.UpdatedByUserId);
		Assert.NotNull(order.UpdatedAt);
	}
}
