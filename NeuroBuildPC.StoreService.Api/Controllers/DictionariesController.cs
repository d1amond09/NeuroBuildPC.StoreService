using MediatR;
using Microsoft.AspNetCore.Mvc;
using NeuroBuildPC.StoreService.Application.Common.Dtos;
using NeuroBuildPC.StoreService.Application.UseCases.Dictionaries.Commands.CreateDictionaryItem;
using NeuroBuildPC.StoreService.Application.UseCases.Dictionaries.Commands.DeleteDictionaryItem;
using NeuroBuildPC.StoreService.Application.UseCases.Dictionaries.Commands.UpdateDictionaryItem;
using NeuroBuildPC.StoreService.Application.UseCases.Dictionaries.Queries.GetDictionaryItems;
using NeuroBuildPC.StoreService.Infrastructure.Common.Persistence;

namespace NeuroBuildPC.StoreService.Api.Controllers;

[Route("api/dictionaries")]
[ApiController]
public class DictionariesController(IMediator mediator) : ControllerBase
{
	[HttpGet("{dictionaryType}")]
	public async Task<IActionResult> GetDictionaryItems(string dictionaryType)
	{
		var result = await mediator.Send(new GetDictionaryItemsQuery(dictionaryType));
		return Ok(result);
	}

	[HttpPost("{dictionaryType}")]
	public async Task<IActionResult> CreateDictionaryItem(string dictionaryType, [FromBody] CreateDictionaryItemDto dto)
	{
		var result = await mediator.Send(new CreateDictionaryItemCommand(dictionaryType, dto.Name));
		return CreatedAtAction(nameof(GetDictionaryItems), new { dictionaryType, id = result.Id }, result);
	}

	[HttpPut("{dictionaryType}/{id:guid}")]
	public async Task<IActionResult> UpdateDictionaryItem(string dictionaryType, Guid id, [FromBody] UpdateDictionaryItemDto dto)
	{
		var result = await mediator.Send(new UpdateDictionaryItemCommand(dictionaryType, id, dto.Name));
		return result ? NoContent() : NotFound();
	}

	[HttpDelete("{dictionaryType}/{id:guid}")]
	public async Task<IActionResult> DeleteDictionaryItem(string dictionaryType, Guid id)
	{
		var result = await mediator.Send(new DeleteDictionaryItemCommand(dictionaryType, id));
		return result ? NoContent() : NotFound();
	}
}