using Moq;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.UseCases.Dictionaries.Commands.CreateDictionaryItem;
using NeuroBuildPC.StoreService.Application.UseCases.Dictionaries.Commands.DeleteDictionaryItem;
using NeuroBuildPC.StoreService.Application.UseCases.Dictionaries.Commands.UpdateDictionaryItem;
using NeuroBuildPC.StoreService.Application.UseCases.Dictionaries.Handlers;
using NeuroBuildPC.StoreService.Application.UseCases.Dictionaries.Queries.GetDictionaryItems;
using NeuroBuildPC.StoreService.Domain.Common;
using NeuroBuildPC.StoreService.Domain.Common.Dictionaries;

namespace NeuroBuildPC.StoreService.Tests.Application;

public class DictionaryHandlersTests
{
	private readonly Mock<IRepositoryManager> _repositoryMock;

	public DictionaryHandlersTests()
	{
		_repositoryMock = new Mock<IRepositoryManager>();
	}

	[Fact]
	public async Task GetDictionaryItemsQuery_ShouldReturnItems()
	{
		var dictionaryType = "manufacturers";
		var entities = new List<DictionaryEntity>
		{
			new Manufacturer("Gigabyte"),
			new Manufacturer("MSI")
		};
		_repositoryMock.Setup(r => r.Dictionary.GetAllAsync(dictionaryType, false)).ReturnsAsync(entities);

		var handler = new GenericDictionaryHandler(_repositoryMock.Object);
		var result = await handler.Handle(new GetDictionaryItemsQuery(dictionaryType), CancellationToken.None);

		Assert.Equal(2, result.Count());
		Assert.Equal("Gigabyte", result.First().Name);
	}

	[Fact]
	public async Task CreateDictionaryItemCommand_ShouldCreateAndSave()
	{
		var dictionaryType = "manufacturers";
		var name = "Kingston";
		_repositoryMock.Setup(r => r.Dictionary.AddAsync(It.IsAny<DictionaryEntity>()));

		var handler = new GenericDictionaryHandler(_repositoryMock.Object);
		var result = await handler.Handle(new CreateDictionaryItemCommand(dictionaryType, name), CancellationToken.None);

		Assert.NotNull(result);
		Assert.Equal("Kingston", result.Name);
		_repositoryMock.Verify(r => r.Dictionary.AddAsync(It.IsAny<DictionaryEntity>()), Times.Once);
		_repositoryMock.Verify(r => r.SaveAsync(), Times.Once);
	}

	[Fact]
	public async Task UpdateDictionaryItemCommand_ShouldReturnTrue_WhenItemExists()
	{
		var dictionaryType = "manufacturers";
		var itemId = Guid.NewGuid();
		var entity = new Manufacturer("AData");
		_repositoryMock.Setup(r => r.Dictionary.GetByIdAsync(dictionaryType, itemId)).ReturnsAsync(entity);

		var handler = new GenericDictionaryHandler(_repositoryMock.Object);
		var result = await handler.Handle(new UpdateDictionaryItemCommand(dictionaryType, itemId, "AData Gaming"), CancellationToken.None);

		Assert.True(result);
		Assert.Equal("AData Gaming", entity.Name);
		_repositoryMock.Verify(r => r.SaveAsync(), Times.Once);
	}

	[Fact]
	public async Task DeleteDictionaryItemCommand_ShouldReturnTrue_WhenItemExists()
	{
		var dictionaryType = "manufacturers";
		var itemId = Guid.NewGuid();
		var entity = new Manufacturer("Crucial");
		_repositoryMock.Setup(r => r.Dictionary.GetByIdAsync(dictionaryType, itemId)).ReturnsAsync(entity);
		_repositoryMock.Setup(r => r.Dictionary.Remove(entity));

		var handler = new GenericDictionaryHandler(_repositoryMock.Object);
		var result = await handler.Handle(new DeleteDictionaryItemCommand(dictionaryType, itemId), CancellationToken.None);

		Assert.True(result);
		_repositoryMock.Verify(r => r.Dictionary.Remove(entity), Times.Once);
		_repositoryMock.Verify(r => r.SaveAsync(), Times.Once);
	}
}
