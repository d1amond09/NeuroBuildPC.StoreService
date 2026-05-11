using NeuroBuildPC.StoreService.Domain.Common;
using NeuroBuildPC.StoreService.Domain.Common.Constants;
using NeuroBuildPC.StoreService.Domain.Common.Dictionaries;

namespace NeuroBuildPC.StoreService.Domain.Components;

public class Storage : PcComponent
{
	public override string ComponentType => ComponentTypes.Storage;

	public Guid StorageTypeId { get; private set; }
	public StorageType StorageType { get; private set; }

	public int CapacityGB { get; private set; }
	public int ReadSpeedMBps { get; private set; }

	protected Storage() : base() { }

	public Storage(string name, Manufacturer manufacturer, decimal price, string? imageUrl, string? desc,
		StorageType type, int capacity, int speed) : base(name, manufacturer, price, imageUrl, desc)
	{
		StorageTypeId = type.Id;
		StorageType = type;
		CapacityGB = capacity;
		ReadSpeedMBps = speed;
	}
}