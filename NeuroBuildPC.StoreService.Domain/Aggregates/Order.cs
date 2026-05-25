using NeuroBuildPC.StoreService.Domain.Common;

namespace NeuroBuildPC.StoreService.Domain.Aggregates;

public class Order : AuditableEntity
{
	public Guid UserId { get; private set; }
	public Guid BuildId { get; private set; }
	public PcBuild Build { get; private set; }
	public decimal TotalPrice { get; private set; }
	public OrderStatus Status { get; private set; }
	public string? PaymentMethod { get; private set; }
	public string? TransactionId { get; private set; }


	public Order(Guid userId, Guid buildId, decimal totalPrice) : base()
	{
		UserId = userId;
		BuildId = buildId;
		TotalPrice = totalPrice;
		Status = OrderStatus.Pending;
	}

	protected Order() { }

	public void UpdateStatus(OrderStatus status, Guid adminId)
	{
		Status = status;
		MarkAsUpdated(adminId);
	}

	public void Pay(string transactionId, string paymentMethod)
	{
		Status = OrderStatus.Paid;
		PaymentMethod = paymentMethod;
		TransactionId = transactionId;
		MarkAsUpdated(UserId);
	}
}