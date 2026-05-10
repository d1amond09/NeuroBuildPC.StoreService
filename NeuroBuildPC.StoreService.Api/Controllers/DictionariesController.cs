using Microsoft.AspNetCore.Mvc;
using NeuroBuildPC.StoreService.Infrastructure.Common.Persistence;

namespace NeuroBuildPC.StoreService.Api.Controllers;

/*[Route("api/dictionaries")]
[ApiController]
public class DictionariesController(AppDbContext context) : ControllerBase
{
	*//*[HttpGet("sockets")]
	public async Task<IActionResult> GetSockets()
	{
		var sockets = await context.SocketTypes
			.OrderBy(s => s.Name)
			.Select(s => new { s.Id, s.Name })
			.ToListAsync();

		return Ok(sockets);
	}

	[HttpGet("manufacturers")]
	public async Task<IActionResult> GetManufacturers()
	{
		var brands = await context.Manufacturers
			.OrderBy(b => b.Name)
			.Select(b => new { b.Id, b.Name })
			.ToListAsync();

		return Ok(brands);
	}*//*
}
*/