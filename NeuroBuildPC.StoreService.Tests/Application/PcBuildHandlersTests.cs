using AutoMapper;
using Moq;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.CreatePcBuild;
using NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.DeletePcBuild;
using NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.RemoveComponentFromBuild;
using NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.UpdatePcBuild;
using NeuroBuildPC.StoreService.Domain.Aggregates;

namespace NeuroBuildPC.StoreService.Tests.Application;

public class PcBuildHandlersTests
{
	private readonly Mock<IRepositoryManager> _repositoryMock;
	private readonly Mock<IMapper> _mapperMock;

	public PcBuildHandlersTests()
	{
		_repositoryMock = new Mock<IRepositoryManager>();
		_mapperMock = new Mock<IMapper>();
	}

	[Fact]
	public async Task CreatePcBuildHandler_ShouldCreateAndSaveBuild()
	{
		var userId = Guid.NewGuid();
		var name = "Ultra Build";
		_repositoryMock.Setup(r => r.PcBuild.CreateBuild(It.IsAny<PcBuild>()));
		_repositoryMock.Setup(r => r.PcBuild.GetBuildAsync(It.IsAny<Guid>(), false)).ReturnsAsync(new PcBuild(userId, name));

		var handler = new CreatePcBuildHandler(_repositoryMock.Object, _mapperMock.Object);
		await handler.Handle(new CreatePcBuildCommand(name, userId), CancellationToken.None);

		_repositoryMock.Verify(r => r.PcBuild.CreateBuild(It.IsAny<PcBuild>()), Times.Once);
		_repositoryMock.Verify(r => r.SaveAsync(), Times.Once);
	}

	[Fact]
	public async Task UpdatePcBuildHandler_ShouldRenameAndSaveBuild()
	{
		var buildId = Guid.NewGuid();
		var build = new PcBuild(Guid.NewGuid(), "Old Name");
		_repositoryMock.Setup(r => r.PcBuild.GetBuildAsync(buildId, true)).ReturnsAsync(build);

		var handler = new UpdatePcBuildHandler(_repositoryMock.Object);
		var result = await handler.Handle(new UpdatePcBuildCommand(buildId, "New Name"), CancellationToken.None);

		Assert.True(result);
		Assert.Equal("New Name", build.BuildName);
		_repositoryMock.Verify(r => r.SaveAsync(), Times.Once);
	}

	[Fact]
	public async Task DeletePcBuildHandler_ShouldDeleteAndSaveBuild()
	{
		var buildId = Guid.NewGuid();
		var build = new PcBuild(Guid.NewGuid(), "To Delete");
		_repositoryMock.Setup(r => r.PcBuild.GetBuildAsync(buildId, true)).ReturnsAsync(build);
		_repositoryMock.Setup(r => r.PcBuild.DeleteBuild(build));

		var handler = new DeletePcBuildHandler(_repositoryMock.Object);
		var result = await handler.Handle(new DeletePcBuildCommand(buildId), CancellationToken.None);

		Assert.True(result);
		_repositoryMock.Verify(r => r.PcBuild.DeleteBuild(build), Times.Once);
		_repositoryMock.Verify(r => r.SaveAsync(), Times.Once);
	}

	[Fact]
	public async Task RemoveComponentFromBuildHandler_ShouldRemoveCpuSuccessfully()
	{
		var buildId = Guid.NewGuid();
		var build = new PcBuild(Guid.NewGuid(), "Build");
		_repositoryMock.Setup(r => r.PcBuild.GetBuildAsync(buildId, true)).ReturnsAsync(build);

		var handler = new RemoveComponentFromBuildHandler(_repositoryMock.Object);
		var result = await handler.Handle(new RemoveComponentFromBuildCommand(buildId, "CPU"), CancellationToken.None);

		Assert.True(result);
		Assert.Null(build.SelectedCpu);
		_repositoryMock.Verify(r => r.SaveAsync(), Times.Once);
	}
}
