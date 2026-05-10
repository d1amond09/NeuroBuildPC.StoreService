using Microsoft.AspNetCore.Mvc;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

namespace NeuroBuildPC.StoreService.Api.Controllers.Components;

[Route("api/ram")]
[ApiController]
public class RamController(IRepositoryManager repository) : ControllerBase
{
	[HttpGet]
	public async Task<IActionResult> GetRam([FromQuery] RamParameters parameters)
	{
		var ram = await repository.Ram.GetAllAsync(parameters, trackChanges: false);
		return Ok(new { items = ram, metaData = ram.MetaData });
	}
}
