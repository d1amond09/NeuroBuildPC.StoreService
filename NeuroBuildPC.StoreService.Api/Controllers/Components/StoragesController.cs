using Microsoft.AspNetCore.Mvc;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

namespace NeuroBuildPC.StoreService.Api.Controllers.Components;

[Route("api/storages")]
[ApiController]
public class StoragesController(IRepositoryManager repository) : ControllerBase
{
	[HttpGet]
	public async Task<IActionResult> GetStorages([FromQuery] StorageParameters parameters)
	{
		var storages = await repository.Storage.GetAllAsync(parameters, trackChanges: false);
		return Ok(new { items = storages, metaData = storages.MetaData });
	}
}
