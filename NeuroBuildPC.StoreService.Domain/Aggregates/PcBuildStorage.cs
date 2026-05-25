using NeuroBuildPC.StoreService.Domain.Common;
using NeuroBuildPC.StoreService.Domain.Components;

namespace NeuroBuildPC.StoreService.Domain.Aggregates;

public class PcBuildStorage
{
	public Guid Id { get; private set; }
	public Guid PcBuildId { get; private set; }
	public Guid StorageId { get; private set; }
	public Storage Storage { get; set; } = null!;

	public PcBuildStorage(Guid pcBuildId, Guid storageId) : base()
	{
		PcBuildId = pcBuildId;
		StorageId = storageId;
	}

	protected PcBuildStorage() { }
}