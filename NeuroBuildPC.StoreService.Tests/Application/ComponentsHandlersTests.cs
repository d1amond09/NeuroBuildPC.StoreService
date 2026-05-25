using Moq;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.UseCases.Components.Common.Commands.DeleteComponent;
using NeuroBuildPC.StoreService.Domain.Common;

namespace NeuroBuildPC.StoreService.Tests.Application;

public class ComponentsHandlersTests
{
	private readonly Mock<IRepositoryManager> _repositoryMock;

	public ComponentsHandlersTests()
	{
		_repositoryMock = new Mock<IRepositoryManager>();
	}

	[Fact]
	public async Task DeleteComponentHandler_ShouldDeleteComponent_WhenComponentExists()
	{
		var componentId = Guid.NewGuid();
		var componentMock = new Mock<PcComponent>();
		_repositoryMock.Setup(r => r.Component.GetByIdAsync(componentId, false)).ReturnsAsync(componentMock.Object);
		_repositoryMock.Setup(r => r.Component.Delete(componentMock.Object));

		var handler = new DeleteComponentHandler(_repositoryMock.Object);
		var result = await handler.Handle(new DeleteComponentCommand(componentId), CancellationToken.None);

		Assert.True(result);
		_repositoryMock.Verify(r => r.Component.Delete(componentMock.Object), Times.Once);
		_repositoryMock.Verify(r => r.SaveAsync(), Times.Once);
	}

	[Fact]
	public async Task DeleteComponentHandler_ShouldReturnFalse_WhenComponentDoesNotExist()
	{
		var componentId = Guid.NewGuid();
		_repositoryMock.Setup(r => r.Component.GetByIdAsync(componentId, false)).ReturnsAsync((PcComponent?)null);

		var handler = new DeleteComponentHandler(_repositoryMock.Object);
		var result = await handler.Handle(new DeleteComponentCommand(componentId), CancellationToken.None);

		Assert.False(result);
		_repositoryMock.Verify(r => r.Component.Delete(It.IsAny<PcComponent>()), Times.Never);
		_repositoryMock.Verify(r => r.SaveAsync(), Times.Never);
	}
}