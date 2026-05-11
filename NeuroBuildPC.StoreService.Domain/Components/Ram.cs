using NeuroBuildPC.StoreService.Domain.Common;
using NeuroBuildPC.StoreService.Domain.Common.Constants;
using NeuroBuildPC.StoreService.Domain.Common.Dictionaries;

namespace NeuroBuildPC.StoreService.Domain.Components;

public class Ram : PcComponent
{
	public override string ComponentType => ComponentTypes.Ram;

	public Guid MemoryTypeId { get; private set; }
	public MemoryType MemoryType { get; private set; }

	public int TotalCapacityGB { get; private set; }
	public int ModulesCount { get; private set; }
	public int SpeedMHz { get; private set; }
	public int CasLatency { get; private set; }

	protected Ram() : base() { }
		 
	public Ram(string name, Manufacturer manufacturer, decimal price, string? imageUrl, string? desc,
		MemoryType type, int capacity, int modules, int speed, int cl) : base(name, manufacturer, price, imageUrl, desc)
	{
		MemoryTypeId = type.Id;
		MemoryType = type;
		TotalCapacityGB = capacity;
		ModulesCount = modules;
		SpeedMHz = speed;
		CasLatency = cl;
	}
}
