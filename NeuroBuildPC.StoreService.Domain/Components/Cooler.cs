using NeuroBuildPC.StoreService.Domain.Common;
using NeuroBuildPC.StoreService.Domain.Common.Constants;
using NeuroBuildPC.StoreService.Domain.Common.Dictionaries;

namespace NeuroBuildPC.StoreService.Domain.Components;

public class Cooler : PcComponent
{
	private readonly List<SocketType> _supportedSockets = [];

	public override string ComponentType => ComponentTypes.Cooler;

	public Guid CoolerTypeId { get; private set; }
	public CoolerType CoolerType { get; private set; }

	public int MaxCoolingTdpW { get; private set; }
	public int HeightMm { get; private set; }

	public IReadOnlyCollection<SocketType> SupportedSockets => _supportedSockets.AsReadOnly();

	public Cooler(string name, Manufacturer manufacturer, decimal price, string? imageUrl, string? desc,
		CoolerType type, int maxTdp, int height) : base(name, manufacturer, price, imageUrl, desc)
	{
		CoolerTypeId = type.Id;
		CoolerType = type;
		MaxCoolingTdpW = maxTdp;
		HeightMm = height;
	}

	protected Cooler() : base() { }

	public void AddSupportedSocket(SocketType socket)
	{
		if (!_supportedSockets.Any(s => s.Id == socket.Id))
			_supportedSockets.Add(socket);
	}

	public void UpdateSupportedSockets(IEnumerable<SocketType> sockets)
	{
		_supportedSockets.Clear();
		_supportedSockets.AddRange(sockets);
	}
}