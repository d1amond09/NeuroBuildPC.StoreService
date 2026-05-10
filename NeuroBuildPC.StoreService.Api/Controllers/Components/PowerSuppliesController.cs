using Microsoft.AspNetCore.Mvc;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

namespace NeuroBuildPC.StoreService.Api.Controllers.Components;

[Route("api/psu")]
[ApiController]
public class PowerSuppliesController(IRepositoryManager repository) : ControllerBase
{
	[HttpGet]
	public async Task<IActionResult> GetPsus([FromQuery] PsuParameters parameters)
	{
		var psus = await repository.Psu.GetAllAsync(parameters, trackChanges: false);
		return Ok(new { items = psus, metaData = psus.MetaData });
	}
}
