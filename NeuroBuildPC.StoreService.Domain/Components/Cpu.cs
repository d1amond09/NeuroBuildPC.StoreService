using NeuroBuildPC.StoreService.Domain.Common;
using NeuroBuildPC.StoreService.Domain.Common.Constants;
using NeuroBuildPC.StoreService.Domain.Common.Dictionaries;

namespace NeuroBuildPC.StoreService.Domain.Components;

public class Cpu : PcComponent
{
	public override string ComponentType => ComponentTypes.Cpu;

	public Guid SocketTypeId { get; private set; }
	public SocketType SocketType { get; private set; }

	public Guid SupportedMemoryId { get; private set; }
	public MemoryType SupportedMemory { get; private set; }

	public int Cores { get; private set; }
	public int Threads { get; private set; }
	public decimal BaseClockGhz { get; private set; }
	public int TdpWattage { get; private set; }
	public bool HasIntegratedGraphics { get; private set; }

	public Cpu(string name, Manufacturer manufacturer, decimal price, string? imageUrl, string? desc,
		SocketType socket, MemoryType memory, int cores, int threads, decimal clock, int tdp, bool hasGraphics) : base(name, manufacturer, price, imageUrl, desc)
	{
		SocketTypeId = socket.Id;
		SocketType = socket;
		SupportedMemoryId = memory.Id;
		SupportedMemory = memory;
		Cores = cores;
		Threads = threads;
		BaseClockGhz = clock;
		TdpWattage = tdp;
		HasIntegratedGraphics = hasGraphics;
	}

	protected Cpu() : base() { }
}
