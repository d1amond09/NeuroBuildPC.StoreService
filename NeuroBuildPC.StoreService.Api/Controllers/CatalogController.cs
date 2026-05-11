using MediatR;
using Microsoft.AspNetCore.Mvc;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;
using NeuroBuildPC.StoreService.Application.UseCases.Components.Cooler.Queries.GetCoolers;
using NeuroBuildPC.StoreService.Application.UseCases.Components.CPUs.Queries.GetCpus;
using NeuroBuildPC.StoreService.Application.UseCases.Components.Gpu.Queries.GetGpus;
using NeuroBuildPC.StoreService.Application.UseCases.Components.Motherboard.Queries.GetMotherboards;
using NeuroBuildPC.StoreService.Application.UseCases.Components.PcCase.Queries.GetCases;
using NeuroBuildPC.StoreService.Application.UseCases.Components.PowerSupply.Queries.GetPowerSupplies;
using NeuroBuildPC.StoreService.Application.UseCases.Components.Ram.Queries.GetRams;
using NeuroBuildPC.StoreService.Application.UseCases.Components.Storage.Queries.GetStorages;
using System.Text.Json;

namespace NeuroBuildPC.StoreService.Api.Controllers;

[ApiController]
public class CatalogController(IMediator mediator) : ControllerBase
{
	[HttpGet("api/cpus")]
	public async Task<IActionResult> GetCpus([FromQuery] CpuParameters parameters)
	{
		var result = await mediator.Send(new GetCpusQuery(parameters));
		Response.Headers.Append("X-Pagination", JsonSerializer.Serialize(result.MetaData));
		return Ok(result.Items);
	}

	[HttpGet("api/gpus")]
	public async Task<IActionResult> GetGpus([FromQuery] GpuParameters parameters)
	{
		var result = await mediator.Send(new GetGpusQuery(parameters));
		Response.Headers.Append("X-Pagination", JsonSerializer.Serialize(result.MetaData));
		return Ok(result.Items);
	}

	[HttpGet("api/motherboards")]
	public async Task<IActionResult> GetMotherboards([FromQuery] MotherboardParameters parameters)
	{
		var result = await mediator.Send(new GetMotherboardsQuery(parameters));
		Response.Headers.Append("X-Pagination", JsonSerializer.Serialize(result.MetaData));
		return Ok(result.Items);
	}

	[HttpGet("api/rams")]
	public async Task<IActionResult> GetRams([FromQuery] RamParameters parameters)
	{
		var result = await mediator.Send(new GetRamsQuery(parameters));
		Response.Headers.Append("X-Pagination", JsonSerializer.Serialize(result.MetaData));
		return Ok(result.Items);
	}

	[HttpGet("api/power-supplies")]
	public async Task<IActionResult> GetPowerSupplies([FromQuery] PsuParameters parameters)
	{
		var result = await mediator.Send(new GetPowerSuppliesQuery(parameters));
		Response.Headers.Append("X-Pagination", JsonSerializer.Serialize(result.MetaData));
		return Ok(result.Items);
	}

	[HttpGet("api/cases")]
	public async Task<IActionResult> GetCases([FromQuery] CaseParameters parameters)
	{
		var result = await mediator.Send(new GetCasesQuery(parameters));
		Response.Headers.Append("X-Pagination", JsonSerializer.Serialize(result.MetaData));
		return Ok(result.Items);
	}

	[HttpGet("api/storages")]
	public async Task<IActionResult> GetStorages([FromQuery] StorageParameters parameters)
	{
		var result = await mediator.Send(new GetStoragesQuery(parameters));
		Response.Headers.Append("X-Pagination", JsonSerializer.Serialize(result.MetaData));
		return Ok(result.Items);
	}

	[HttpGet("api/coolers")]
	public async Task<IActionResult> GetCoolers([FromQuery] CoolerParameters parameters)
	{
		var result = await mediator.Send(new GetCoolersQuery(parameters));
		Response.Headers.Append("X-Pagination", JsonSerializer.Serialize(result.MetaData));
		return Ok(result.Items);
	}
}