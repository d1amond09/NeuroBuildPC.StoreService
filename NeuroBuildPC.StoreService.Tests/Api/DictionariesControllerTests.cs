using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NeuroBuildPC.StoreService.Api.Controllers;
using NeuroBuildPC.StoreService.Application.Common.Dtos;
using NeuroBuildPC.StoreService.Application.UseCases.Dictionaries.Commands.CreateDictionaryItem;
using NeuroBuildPC.StoreService.Application.UseCases.Dictionaries.Commands.DeleteDictionaryItem;
using NeuroBuildPC.StoreService.Application.UseCases.Dictionaries.Commands.UpdateDictionaryItem;
using NeuroBuildPC.StoreService.Application.UseCases.Dictionaries.Queries.GetDictionaryItems;

namespace NeuroBuildPC.StoreService.Tests.Api;

public class DictionariesControllerTests
{
	private readonly Mock<IMediator> _mediatorMock;
	private readonly DictionariesController _controller;

	public DictionariesControllerTests()
	{
		_mediatorMock = new Mock<IMediator>();
		_controller = new DictionariesController(_mediatorMock.Object);
	}

	[Fact]
	public async Task GetDictionaryItems_ShouldReturnOk_WithItems()
	{
		var dictionaryType = "manufacturers";
		var expectedItems = new List<DictionaryItemDto>
		{
			new(Guid.NewGuid(), "Intel"),
			new(Guid.NewGuid(), "AMD")
		};
		_mediatorMock.Setup(m => m.Send(It.IsAny<GetDictionaryItemsQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(expectedItems);

		var result = await _controller.GetDictionaryItems(dictionaryType);

		var okResult = Assert.IsType<OkObjectResult>(result);
		var returnedItems = Assert.IsType<List<DictionaryItemDto>>(okResult.Value);
		Assert.Equal(2, returnedItems.Count);
	}

	[Fact]
	public async Task CreateDictionaryItem_ShouldReturnCreatedAtAction()
	{
		var dictionaryType = "manufacturers";
		var dto = new CreateDictionaryItemDto("ASUS");
		var expectedItem = new DictionaryItemDto(Guid.NewGuid(), "ASUS");
		_mediatorMock.Setup(m => m.Send(It.IsAny<CreateDictionaryItemCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(expectedItem);

		var result = await _controller.CreateDictionaryItem(dictionaryType, dto);

		var createdResult = Assert.IsType<CreatedAtActionResult>(result);
		var returnedItem = Assert.IsType<DictionaryItemDto>(createdResult.Value);
		Assert.Equal("ASUS", returnedItem.Name);
	}

	[Fact]
	public async Task UpdateDictionaryItem_ShouldReturnNoContent_WhenSuccessful()
	{
		var dictionaryType = "manufacturers";
		var itemId = Guid.NewGuid();
		var dto = new UpdateDictionaryItemDto("MSI");
		_mediatorMock.Setup(m => m.Send(It.IsAny<UpdateDictionaryItemCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

		var result = await _controller.UpdateDictionaryItem(dictionaryType, itemId, dto);

		Assert.IsType<NoContentResult>(result);
	}

	[Fact]
	public async Task DeleteDictionaryItem_ShouldReturnNoContent_WhenSuccessful()
	{
		var dictionaryType = "manufacturers";
		var itemId = Guid.NewGuid();
		_mediatorMock.Setup(m => m.Send(It.IsAny<DeleteDictionaryItemCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

		var result = await _controller.DeleteDictionaryItem(dictionaryType, itemId);

		Assert.IsType<NoContentResult>(result);
	}
}
