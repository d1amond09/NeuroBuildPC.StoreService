using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NeuroBuildPC.StoreService.Api.Controllers;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Application.UseCases.Components.Common.Commands.CreateComponent;
using NeuroBuildPC.StoreService.Application.UseCases.Components.Common.Commands.DeleteComponent;
using NeuroBuildPC.StoreService.Application.UseCases.Components.Common.Commands.UpdateComponent;
using NeuroBuildPC.StoreService.Application.UseCases.Components.Common.Queries.GetComponentById;

namespace NeuroBuildPC.StoreService.Tests.Api;

public class ComponentsControllerTests
{
	private readonly Mock<IMediator> _mediatorMock;
	private readonly ComponentsController _controller;

	public ComponentsControllerTests()
	{
		_mediatorMock = new Mock<IMediator>();
		_controller = new ComponentsController(_mediatorMock.Object);
	}

	[Fact]
	public async Task GetComponent_ShouldReturnOk_WithDetails_WhenComponentExists()
	{
		var componentId = Guid.NewGuid();
		var expectedDetails = new CpuDetailsDto { Id = componentId, Name = "Intel Core i9" };
		_mediatorMock.Setup(m => m.Send(It.IsAny<GetComponentByIdQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(expectedDetails);

		var result = await _controller.GetComponent(componentId);

		var okResult = Assert.IsType<OkObjectResult>(result);
		var returnedDetails = Assert.IsType<CpuDetailsDto>(okResult.Value);
		Assert.Equal("Intel Core i9", returnedDetails.Name);
	}

	[Fact]
	public async Task GetComponent_ShouldReturnNotFound_WhenComponentDoesNotExist()
	{
		var componentId = Guid.NewGuid();
		_mediatorMock.Setup(m => m.Send(It.IsAny<GetComponentByIdQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync((ComponentDetailsDto?)null);

		var result = await _controller.GetComponent(componentId);

		Assert.IsType<NotFoundResult>(result);
	}

	[Fact]
	public async Task CreateComponent_ShouldReturnCreatedAtAction()
	{
		var dto = new CreateCpuDto { Name = "AMD Ryzen 9" };
		var expectedDetails = new CpuDetailsDto { Id = Guid.NewGuid(), Name = dto.Name };
		_mediatorMock.Setup(m => m.Send(It.IsAny<CreateComponentCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(expectedDetails);

		var result = await _controller.CreateComponent(dto);

		var createdResult = Assert.IsType<CreatedAtActionResult>(result);
		var returnedDetails = Assert.IsType<CpuDetailsDto>(createdResult.Value);
		Assert.Equal("AMD Ryzen 9", returnedDetails.Name);
	}

	[Fact]
	public async Task UpdateComponent_ShouldReturnNoContent_WhenSuccessful()
	{
		var componentId = Guid.NewGuid();
		var dto = new UpdateCpuDto { Name = "AMD Ryzen 9 v2" };
		_mediatorMock.Setup(m => m.Send(It.IsAny<UpdateComponentCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

		var result = await _controller.UpdateComponent(componentId, dto);

		Assert.IsType<NoContentResult>(result);
	}

	[Fact]
	public async Task DeleteComponent_ShouldReturnNoContent_WhenSuccessful()
	{
		var componentId = Guid.NewGuid();
		_mediatorMock.Setup(m => m.Send(It.IsAny<DeleteComponentCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

		var result = await _controller.DeleteComponent(componentId);

		Assert.IsType<NoContentResult>(result);
	}
}
