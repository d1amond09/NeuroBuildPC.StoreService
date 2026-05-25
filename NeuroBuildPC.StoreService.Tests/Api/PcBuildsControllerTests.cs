using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NeuroBuildPC.StoreService.Api.Controllers;
using NeuroBuildPC.StoreService.Application.Common.Dtos;
using NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.AddComponentToBuild;
using NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.CheckBuildCompatibility;
using NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.CreatePcBuild;
using NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.DeletePcBuild;
using NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.RemoveComponentFromBuild;

namespace NeuroBuildPC.StoreService.Tests.Api;

public class PcBuildsControllerTests
{
	private readonly Mock<IMediator> _mediatorMock;
	private readonly PcBuildsController _controller;

	public PcBuildsControllerTests()
	{
		_mediatorMock = new Mock<IMediator>();
		_controller = new PcBuildsController(_mediatorMock.Object);
	}

	[Fact]
	public async Task CreateBuild_ShouldReturnCreatedAtAction()
	{
		var dto = new CreatePcBuildDto("My Rig", Guid.NewGuid());
		var expectedDetails = new PcBuildDetailsDto { Id = Guid.NewGuid(), Name = dto.Name, UserId = dto.UserId };
		_mediatorMock.Setup(m => m.Send(It.IsAny<CreatePcBuildCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(expectedDetails);

		var result = await _controller.CreateBuild(dto);

		var createdResult = Assert.IsType<CreatedAtActionResult>(result);
		var returnedDetails = Assert.IsType<PcBuildDetailsDto>(createdResult.Value);
		Assert.Equal("My Rig", returnedDetails.Name);
	}

	[Fact]
	public async Task DeleteBuild_ShouldReturnNoContent_WhenSuccessful()
	{
		var buildId = Guid.NewGuid();
		_mediatorMock.Setup(m => m.Send(It.IsAny<DeletePcBuildCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

		var result = await _controller.DeleteBuild(buildId);

		Assert.IsType<NoContentResult>(result);
	}

	[Fact]
	public async Task AddComponent_ShouldReturnOk_WhenSuccessful()
	{
		var buildId = Guid.NewGuid();
		var componentId = Guid.NewGuid();
		_mediatorMock.Setup(m => m.Send(It.IsAny<AddComponentToBuildCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

		var result = await _controller.AddComponent(buildId, componentId);

		Assert.IsType<OkResult>(result);
	}

	[Fact]
	public async Task AddComponent_ShouldReturnBadRequest_WhenFailed()
	{
		var buildId = Guid.NewGuid();
		var componentId = Guid.NewGuid();
		_mediatorMock.Setup(m => m.Send(It.IsAny<AddComponentToBuildCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);

		var result = await _controller.AddComponent(buildId, componentId);

		var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
		Assert.Equal("Сборка или компонент не найдены.", badRequestResult.Value);
	}

	[Fact]
	public async Task RemoveComponent_ShouldReturnNoContent_WhenSuccessful()
	{
		var buildId = Guid.NewGuid();
		var componentType = "CPU";
		_mediatorMock.Setup(m => m.Send(It.IsAny<RemoveComponentFromBuildCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

		var result = await _controller.RemoveComponent(buildId, componentType);

		Assert.IsType<NoContentResult>(result);
	}

	[Fact]
	public async Task CheckCompatibility_ShouldReturnOk_WithResult()
	{
		var buildId = Guid.NewGuid();
		var expectedResult = new CompatibilityResultDto { IsCompatible = true, CompatibilityScore = 0.95 };
		_mediatorMock.Setup(m => m.Send(It.IsAny<CheckBuildCompatibilityCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(expectedResult);

		var result = await _controller.CheckCompatibility(buildId);

		var okResult = Assert.IsType<OkObjectResult>(result);
		var returnedResult = Assert.IsType<CompatibilityResultDto>(okResult.Value);
		Assert.True(returnedResult.IsCompatible);
		Assert.Equal(0.95, returnedResult.CompatibilityScore);
	}
}
