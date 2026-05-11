using NeuroBuildPC.StoreService.Domain.Common;
using NeuroBuildPC.StoreService.Domain.Common.Constants;
using NeuroBuildPC.StoreService.Domain.Common.Dictionaries;

namespace NeuroBuildPC.StoreService.Domain.Components;

public class Motherboard : PcComponent
{
	public override string ComponentType => ComponentTypes.Motherboard;

	public Guid SocketTypeId { get; private set; }
	public SocketType SocketType { get; private set; }

	public Guid FormFactorId { get; private set; }
	public FormFactor FormFactor { get; private set; }

	public Guid SupportedMemoryId { get; private set; }
	public MemoryType SupportedMemory { get; private set; }

	public string Chipset { get; private set; }
	public int MemorySlots { get; private set; }
	public int MaxMemoryCapacityGB { get; private set; }
	public int M2Slots { get; private set; }

	protected Motherboard() : base() { }

	public Motherboard(string name, Manufacturer manufacturer, decimal price, string? imageUrl, string? desc,
		SocketType socket, FormFactor formFactor, MemoryType memory, string chipset, int slots, int maxMem, int m2Slots) : base(name, manufacturer, price, imageUrl, desc)
	{
		SocketTypeId = socket.Id;
		SocketType = socket;
		FormFactorId = formFactor.Id;
		FormFactor = formFactor;
		SupportedMemoryId = memory.Id;
		SupportedMemory = memory;
		Chipset = chipset;
		MemorySlots = slots;
		MaxMemoryCapacityGB = maxMem;
		M2Slots = m2Slots;
	}

}
