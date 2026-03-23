namespace NeuroBuildPC.StoreService.Domain.Common;

public abstract class AuditableEntity : BaseEntity
{
	public DateTime CreatedAt { get; protected set; }
	public DateTime? UpdatedAt { get; protected set; }
	public Guid? UpdatedByUserId { get; protected set; }

	protected AuditableEntity() : base()
	{
		CreatedAt = DateTime.UtcNow;
	}

	protected void UpdateName(string name, Guid adminId)
	{
		if (string.IsNullOrEmpty(name)) throw new ArgumentException("New name cannot be empty!");
		Name = name;
		MarkAsUpdated(adminId);
	}

	public void MarkAsUpdated(Guid userId)
	{
		UpdatedAt = DateTime.UtcNow;
		UpdatedByUserId = userId;
	}

}
