using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Application.UseCases.Components.Common.Commands.CreateComponent;
using NeuroBuildPC.StoreService.Application.UseCases.Components.Common.Commands.DeleteComponent;
using NeuroBuildPC.StoreService.Application.UseCases.Components.Common.Commands.UpdateComponent;
using NeuroBuildPC.StoreService.Application.UseCases.Components.Common.Queries.GetComponentById;

namespace NeuroBuildPC.StoreService.Api.Controllers;

[Route("api/components")]
[ApiController]
public class ComponentsController(IMediator mediator) : ControllerBase
{
	[HttpGet("{id:guid}")]
	public async Task<IActionResult> GetComponent(Guid id)
	{
		var result = await mediator.Send(new GetComponentByIdQuery(id));
		return result == null ? NotFound() : Ok(result);
	}

	[HttpPost]
	public async Task<IActionResult> CreateComponent([FromBody] CreateComponentBaseDto dto)
	{
		var result = await mediator.Send(new CreateComponentCommand(dto));
		return CreatedAtAction(nameof(GetComponent), new { id = result.Id }, result);
	}

	[HttpPut("{id:guid}")]
	public async Task<IActionResult> UpdateComponent(Guid id, [FromBody] UpdateComponentBaseDto dto)
	{
		var result = await mediator.Send(new UpdateComponentCommand(id, dto));
		return result ? NoContent() : NotFound();
	}

	[HttpDelete("{id:guid}")]
	public async Task<IActionResult> DeleteComponent(Guid id)
	{
		var result = await mediator.Send(new DeleteComponentCommand(id));
		return result ? NoContent() : NotFound();
	}
}
