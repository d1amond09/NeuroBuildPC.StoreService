using MediatR;
using Microsoft.AspNetCore.Mvc;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;
using NeuroBuildPC.StoreService.Application.UseCases.Components.CPUs.Commands.CreateCpu;
using NeuroBuildPC.StoreService.Application.UseCases.Components.CPUs.Queries.GetCpus;

namespace NeuroBuildPC.StoreService.Api.Controllers.Components;

[Route("api/cpus")]
[ApiController]
public class CpusController(IMediator mediator) : ControllerBase
{
	[HttpGet]
	public async Task<IActionResult> GetCpus([FromQuery] CpuParameters parameters)
	{
		var (Items, MetaData) = await mediator.Send(new GetCpusQuery(parameters));

		Response.Headers.Add("X-Pagination", System.Text.Json.JsonSerializer.Serialize(MetaData));
		return Ok(Items);
	}

	[HttpPost]
	public async Task<IActionResult> CreateCpu([FromBody] CreateCpuCommand command)
	{
		var result = await mediator.Send(command);
		return CreatedAtAction(nameof(GetCpus), new { id = result.Id }, result);
	}
}
