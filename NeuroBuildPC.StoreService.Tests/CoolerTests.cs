using NeuroBuildPC.StoreService.Domain.Common.Dictionaries;
using NeuroBuildPC.StoreService.Domain.Components;

namespace NeuroBuildPC.StoreService.Tests;

public class CoolerTests
{
	[Fact]
	public void AddSupportedSocket_ShouldAddSocketToCollection_WhenNotAlreadyPresent()
	{
		var manufacturer = new Manufacturer("BeQuiet");
		var type = new CoolerType("Air");
		var cooler = new Cooler("Pure Rock 2", manufacturer, 40.00m, null, null, type, 150, 155);
		var socket = new SocketType("AM4");

		cooler.AddSupportedSocket(socket);

		Assert.Single(cooler.SupportedSockets);
		Assert.Contains(socket, cooler.SupportedSockets);
	}

	[Fact]
	public void AddSupportedSocket_ShouldNotAddDuplicateSockets()
	{
		var manufacturer = new Manufacturer("BeQuiet");
		var type = new CoolerType("Air");
		var cooler = new Cooler("Pure Rock 2", manufacturer, 40.00m, null, null, type, 150, 155);
		var socket = new SocketType("AM4");

		cooler.AddSupportedSocket(socket);
		cooler.AddSupportedSocket(socket);

		Assert.Single(cooler.SupportedSockets);
	}

	[Fact]
	public void UpdateSupportedSockets_ShouldReplaceCollectionSuccessfully()
	{
		var manufacturer = new Manufacturer("BeQuiet");
		var type = new CoolerType("Air");
		var cooler = new Cooler("Pure Rock 2", manufacturer, 40.00m, null, null, type, 150, 155);
		var socket1 = new SocketType("AM4");
		var socket2 = new SocketType("LGA1700");

		cooler.AddSupportedSocket(socket1);
		cooler.UpdateSupportedSockets(new List<SocketType> { socket2 });

		Assert.Single(cooler.SupportedSockets);
		Assert.Contains(socket2, cooler.SupportedSockets);
		Assert.DoesNotContain(socket1, cooler.SupportedSockets);
	}
}
