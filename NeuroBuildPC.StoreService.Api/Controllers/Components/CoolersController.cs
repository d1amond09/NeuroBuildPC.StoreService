using Microsoft.AspNetCore.Mvc;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

namespace NeuroBuildPC.StoreService.Api.Controllers.Components;

[Route("api/coolers")]
[ApiController]
public class CoolersController(IRepositoryManager repository) : ControllerBase
{
	[HttpGet]
	public async Task<IActionResult> GetCoolers([FromQuery] CoolerParameters parameters)
	{
		var coolers = await repository.Cooler.GetAllAsync(parameters, trackChanges: false);
		return Ok(new { items = coolers, metaData = coolers.MetaData });
	}
}
