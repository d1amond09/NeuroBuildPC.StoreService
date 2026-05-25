using Moq;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.UseCases.Orders;
using NeuroBuildPC.StoreService.Application.UseCases.Orders.Commands.CreateOrder;
using NeuroBuildPC.StoreService.Application.UseCases.Orders.Commands.DeleteOrder;
using NeuroBuildPC.StoreService.Domain.Aggregates;

namespace NeuroBuildPC.StoreService.Tests.Application;

public class OrderHandlersTests
{
	private readonly Mock<IRepositoryManager> _repositoryMock;
	private readonly Mock<IWebPayService> _webPayServiceMock;

	public OrderHandlersTests()
	{
		_repositoryMock = new Mock<IRepositoryManager>();
		_webPayServiceMock = new Mock<IWebPayService>();
	}

	[Fact]
	public async Task CreateOrderCommand_ShouldThrowException_WhenBuildNotAiChecked()
	{
		var buildId = Guid.NewGuid();
		var userId = Guid.NewGuid();
		var build = new PcBuild(userId, "Build");

		_repositoryMock.Setup(r => r.PcBuild.GetBuildAsync(buildId, It.IsAny<bool>())).ReturnsAsync(build);
		var handler = new OrderHandlers(_repositoryMock.Object);

		await Assert.ThrowsAsync<InvalidOperationException>(() =>
			handler.Handle(new CreateOrderCommand(userId, buildId), CancellationToken.None));
	}

	[Fact]
	public async Task CreateOrderCommand_ShouldThrowException_WhenAiScoreLessThanPointSeven()
	{
		var buildId = Guid.NewGuid();
		var userId = Guid.NewGuid();
		var build = new PcBuild(userId, "Build");
		build.UpdateAiScore(0.5);

		_repositoryMock.Setup(r => r.PcBuild.GetBuildAsync(buildId, It.IsAny<bool>())).ReturnsAsync(build);
		var handler = new OrderHandlers(_repositoryMock.Object);

		await Assert.ThrowsAsync<InvalidOperationException>(() =>
			handler.Handle(new CreateOrderCommand(userId, buildId), CancellationToken.None));
	}

	[Fact]
	public async Task DeleteOrderCommand_ShouldRestoreBuildAndCallDeleteOnOrder()
	{
		var orderId = Guid.NewGuid();
		var buildId = Guid.NewGuid();
		var order = new Order(Guid.NewGuid(), buildId, 500.00m);
		var build = new PcBuild(Guid.NewGuid(), "Archived Build");
		build.MarkAsOrdered();

		_repositoryMock.Setup(r => r.Order.GetOrderByIdAsync(orderId, true)).ReturnsAsync(order);
		_repositoryMock.Setup(r => r.PcBuild.GetBuildAsync(buildId, true)).ReturnsAsync(build);
		_repositoryMock.Setup(r => r.Order.DeleteOrder(order));

		var handler = new OrderHandlers(_repositoryMock.Object);
		var result = await handler.Handle(new DeleteOrderCommand(orderId), CancellationToken.None);

		Assert.True(result);
		Assert.False(build.IsOrdered);
		_repositoryMock.Verify(r => r.Order.DeleteOrder(order), Times.Once);
		_repositoryMock.Verify(r => r.SaveAsync(), Times.Once);
	}

	[Fact]
	public async Task DeleteOrderCommand_ShouldThrowException_WhenOrderIsAlreadyPaid()
	{
		var orderId = Guid.NewGuid();
		var order = new Order(Guid.NewGuid(), Guid.NewGuid(), 500.00m);
		order.Pay("TXN", "Card");

		_repositoryMock.Setup(r => r.Order.GetOrderByIdAsync(orderId, true)).ReturnsAsync(order);
		var handler = new OrderHandlers(_repositoryMock.Object);

		await Assert.ThrowsAsync<InvalidOperationException>(() =>
			handler.Handle(new DeleteOrderCommand(orderId), CancellationToken.None));
	}
}