using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;
using NeuroBuildPC.StoreService.Application.UseCases.Components.Common.Commands.CreateComponent;
using NeuroBuildPC.StoreService.Application.UseCases.Components.Common.Commands.DeleteComponent;
using NeuroBuildPC.StoreService.Application.UseCases.Components.Common.Commands.UpdateComponent;
using NeuroBuildPC.StoreService.Application.UseCases.Components.Common.Queries.GetAllComponents;
using NeuroBuildPC.StoreService.Application.UseCases.Components.Common.Queries.GetComponentById;
using System.Text.Json;

namespace NeuroBuildPC.StoreService.Api.Controllers;

[Route("api/components")]
[ApiController]
public class ComponentsController(IMediator mediator) : ControllerBase
{
	[HttpGet]
	public async Task<IActionResult> GetAllComponents([FromQuery] ComponentParameters parameters)
	{
		var result = await mediator.Send(new GetAllComponentsQuery(parameters));
		Response.Headers.Append("X-Pagination", JsonSerializer.Serialize(result.MetaData));
		return Ok(result.Items);
	}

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

	[HttpPost("upload-image")]
	public async Task<IActionResult> UploadImage(IFormFile file, [FromServices] ICloudinaryService cloudinary)
	{
		if (file == null || file.Length == 0) return BadRequest("File is empty");

		var result = await cloudinary.UploadImageAsync(file);
		if (result == null) return StatusCode(500, "Image upload failed");

		return Ok(new { imageUrl = result.Value.SecureUrl });
	}
}
