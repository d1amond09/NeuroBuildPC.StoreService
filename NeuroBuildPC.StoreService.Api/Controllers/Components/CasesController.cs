using Microsoft.AspNetCore.Mvc;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

namespace NeuroBuildPC.StoreService.Api.Controllers.Components;

[Route("api/cases")]
[ApiController]
public class CasesController(IRepositoryManager repository) : ControllerBase
{
	[HttpGet]
	public async Task<IActionResult> GetCases([FromQuery] CaseParameters parameters)
	{
		var cases = await repository.Case.GetAllAsync(parameters, trackChanges: false);
		return Ok(new { items = cases, metaData = cases.MetaData });
	}
}