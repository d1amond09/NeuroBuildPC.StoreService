using MediatR;
using Microsoft.AspNetCore.Mvc;
using NeuroBuildPC.StoreService.Application.Common.Dtos;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;
using NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.AddComponentToBuild;
using NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.CheckBuildCompatibility;
using NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.CreatePcBuild;
using NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.DeletePcBuild;
using NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.RemoveComponentFromBuild;
using NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.RemoveStorageFromBuild;
using NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.UpdatePcBuild;
using NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Queries.GetPcBuildById;
using NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Queries.GetPcBuilds;
using System.Text.Json;

namespace NeuroBuildPC.StoreService.Api.Controllers;

[Route("api/pc-builds")]
[ApiController]
public class PcBuildsController(IMediator mediator) : ControllerBase
{
	[HttpGet]
	[ProducesResponseType(200)]
	public async Task<IActionResult> GetBuilds([FromQuery] PcBuildParameters parameters)
	{
		var (items, metaData) = await mediator.Send(new GetPcBuildsQuery(parameters));

		Response.Headers.Append("X-Pagination", JsonSerializer.Serialize(metaData));

		return Ok(items);
	}

	[HttpGet("{id:guid}")]
	public async Task<IActionResult> GetBuild(Guid id)
	{
		var result = await mediator.Send(new GetPcBuildByIdQuery(id));
		return result == null ? NotFound() : Ok(result);
	}

	[HttpPost]
	public async Task<IActionResult> CreateBuild([FromBody] CreatePcBuildDto dto)
	{
		var result = await mediator.Send(new CreatePcBuildCommand(dto.Name, dto.UserId));
		return CreatedAtAction(nameof(GetBuild), new { id = result.Id }, result);
	}

	[HttpPut("{id:guid}")]
	public async Task<IActionResult> UpdateBuild(Guid id, [FromBody] UpdatePcBuildDto dto)
	{
		var result = await mediator.Send(new UpdatePcBuildCommand(id, dto.Name));
		return result ? NoContent() : NotFound();
	}

	[HttpDelete("{id:guid}")]
	public async Task<IActionResult> DeleteBuild(Guid id)
	{
		var result = await mediator.Send(new DeletePcBuildCommand(id));
		return result ? NoContent() : NotFound();
	}

	[HttpPost("{buildId:guid}/components")]
	public async Task<IActionResult> AddComponent(Guid buildId, [FromBody] Guid componentId)
	{
		var result = await mediator.Send(new AddComponentToBuildCommand(buildId, componentId));
		return result ? Ok() : BadRequest("Сборка или компонент не найдены.");
	}

	[HttpDelete("{buildId:guid}/components/{componentType}")]
	[HttpDelete("{buildId:guid}/components/{componentType}/{componentId:guid}")]
	public async Task<IActionResult> RemoveComponent(Guid buildId, string componentType, Guid? componentId = null)
	{
		var result = await mediator.Send(new RemoveComponentFromBuildCommand(buildId, componentType, componentId));
		return result ? NoContent() : NotFound();
	}


	[HttpDelete("{buildId:guid}/components/storages/{storageId:guid}")]
	public async Task<IActionResult> RemoveStorage(Guid buildId, Guid storageId)
	{
		var result = await mediator.Send(new RemoveStorageFromBuildCommand(buildId, storageId));
		return result ? NoContent() : NotFound();
	}

	[HttpPost("{buildId:guid}/check-compatibility")]
	public async Task<IActionResult> CheckCompatibility(Guid buildId)
	{
		var result = await mediator.Send(new CheckBuildCompatibilityCommand(buildId));
		return Ok(result);
	}
}