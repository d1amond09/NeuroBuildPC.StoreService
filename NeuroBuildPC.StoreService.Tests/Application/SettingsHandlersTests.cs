using Moq;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.UseCases.AiConfig;
using NeuroBuildPC.StoreService.Application.UseCases.AiConfig.Commands.UpdateAiConfig;
using NeuroBuildPC.StoreService.Application.UseCases.AiConfig.Queries.GetAiConfig;
using NeuroBuildPC.StoreService.Domain.Aggregates;

namespace NeuroBuildPC.StoreService.Tests.Application;

public class SettingsHandlersTests
{
	private readonly Mock<IRepositoryManager> _repositoryMock;

	public SettingsHandlersTests()
	{
		_repositoryMock = new Mock<IRepositoryManager>();
	}

	[Fact]
	public async Task GetAiConfigQuery_ShouldReturnNull_WhenNoConfigExists()
	{
		_repositoryMock.Setup(r => r.AiConfiguration.GetConfigurationAsync(false)).ReturnsAsync((AiConfiguration?)null);
		var handler = new SettingsHandlers(_repositoryMock.Object);

		var result = await handler.Handle(new GetAiConfigQuery(), CancellationToken.None);

		Assert.Null(result);
	}

	[Fact]
	public async Task UpdateAiConfigCommand_ShouldCreateNewConfig_WhenNoneExists()
	{
		_repositoryMock.Setup(r => r.AiConfiguration.GetConfigurationAsync(true)).ReturnsAsync((AiConfiguration?)null);
		_repositoryMock.Setup(r => r.AiConfiguration.CreateConfiguration(It.IsAny<AiConfiguration>()));

		var handler = new SettingsHandlers(_repositoryMock.Object);
		var result = await handler.Handle(new UpdateAiConfigCommand("gemini-1.5", "key"), CancellationToken.None);

		Assert.NotNull(result);
		Assert.Equal("gemini-1.5", result.ModelName);
		Assert.Equal("key", result.ApiKey);
		_repositoryMock.Verify(r => r.AiConfiguration.CreateConfiguration(It.IsAny<AiConfiguration>()), Times.Once);
		_repositoryMock.Verify(r => r.SaveAsync(), Times.Once);
	}

	[Fact]
	public async Task UpdateAiConfigCommand_ShouldUpdateExistingConfig()
	{
		var existingConfig = new AiConfiguration("old-model", "old-key");
		_repositoryMock.Setup(r => r.AiConfiguration.GetConfigurationAsync(true)).ReturnsAsync(existingConfig);

		var handler = new SettingsHandlers(_repositoryMock.Object);
		var result = await handler.Handle(new UpdateAiConfigCommand("new-model", "new-key"), CancellationToken.None);

		Assert.NotNull(result);
		Assert.Equal("new-model", result.ModelName);
		Assert.Equal("new-key", result.ApiKey);
		_repositoryMock.Verify(r => r.SaveAsync(), Times.Once);
	}
}
