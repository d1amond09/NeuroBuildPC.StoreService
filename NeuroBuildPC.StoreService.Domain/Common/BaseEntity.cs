namespace NeuroBuildPC.StoreService.Domain.Common;

public abstract class BaseEntity
{
	public Guid Id { get; protected set; }

	public string Name { get; protected set; }

	protected BaseEntity()
	{
		Id = Guid.NewGuid();
		Name = string.Empty;
	}
}

