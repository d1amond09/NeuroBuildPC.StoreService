using Microsoft.AspNetCore.Mvc;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

namespace NeuroBuildPC.StoreService.Api.Controllers.Components;

[Route("api/gpus")]
[ApiController]
public class GpusController(IRepositoryManager repository) : ControllerBase
{
	[HttpGet]
	public async Task<IActionResult> GetGpus([FromQuery] GpuParameters parameters)
	{
		var gpus = await repository.Gpu.GetAllAsync(parameters, trackChanges: false);
		return Ok(new { items = gpus, metaData = gpus.MetaData });
	}

	[HttpGet("{id:guid}")]
	public async Task<IActionResult> GetGpu(Guid id)
	{
		var gpu = await repository.Gpu.GetByIdAsync(id, trackChanges: false);
		return gpu == null ? NotFound() : Ok(gpu);
	}
}
