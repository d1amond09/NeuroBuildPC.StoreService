using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeuroBuildPC.StoreService.Application.Common.Dtos;
using NeuroBuildPC.StoreService.Application.UseCases.AiConfig.Commands.UpdateAiConfig;
using NeuroBuildPC.StoreService.Application.UseCases.AiConfig.Queries.GetAiConfig;
using NeuroBuildPC.StoreService.Domain.Aggregates;
using NeuroBuildPC.StoreService.Infrastructure.Common.Persistence;

namespace NeuroBuildPC.StoreService.Api.Controllers;

[Route("api/settings")]
[ApiController]
public class SettingsController(IMediator mediator) : ControllerBase
{
	[HttpGet]
	public async Task<IActionResult> GetSettings()
	{
		var config = await mediator.Send(new GetAiConfigQuery());
		return Ok(config ?? new AiConfiguration("", ""));
	}

	[HttpPost]
	public async Task<IActionResult> UpdateSettings([FromBody] AiConfigDto dto) =>
		Ok(await mediator.Send(new UpdateAiConfigCommand(dto.ModelName, dto.ApiKey)));
}