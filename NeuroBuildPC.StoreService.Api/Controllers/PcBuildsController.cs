using Microsoft.AspNetCore.Mvc;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Domain.Aggregates;

namespace NeuroBuildPC.StoreService.Api.Controllers;

[Route("api/pc-builds")]
[ApiController]
public class PcBuildsController(IRepositoryManager repository) : ControllerBase
{
	private readonly IRepositoryManager _repository = repository;

	[HttpGet("{id:guid}")]
	[ProducesResponseType(200)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> GetBuildById(Guid id)
	{
		var build = await _repository.PcBuild.GetBuildAsync(id, trackChanges: false);

		if (build == null)
			return NotFound(new { Message = $"Сборка с ID {id} не найдена." });

		return Ok(build);
	}

	[HttpPost]
	[ProducesResponseType(201)]
	public async Task<IActionResult> CreateNewBuild([FromBody] string buildName, [FromHeader] Guid userId)
	{
		var newBuild = new PcBuild(userId, buildName);

		_repository.PcBuild.CreateBuild(newBuild);
		await _repository.SaveAsync();

		return CreatedAtAction(nameof(GetBuildById), new { id = newBuild.Id }, newBuild);
	}
}