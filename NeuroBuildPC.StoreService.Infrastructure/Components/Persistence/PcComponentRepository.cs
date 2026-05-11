using Microsoft.EntityFrameworkCore;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Domain.Common;
using NeuroBuildPC.StoreService.Domain.Components;
using NeuroBuildPC.StoreService.Infrastructure.Common.Persistence;

namespace NeuroBuildPC.StoreService.Infrastructure.Components.Persistence;

public class PcComponentRepository(AppDbContext db) : RepositoryBase<PcComponent>(db), IPcComponentRepository
{
	public async Task<PcComponent?> GetByIdAsync(Guid id, bool trackChanges) =>
		await FindByCondition(c => c.Id == id, trackChanges)
			.Include(c => c.Manufacturer)

			.Include(c => (c as Cpu)!.SocketType)
			.Include(c => (c as Cpu)!.SupportedMemory)
			.Include(c => (c as Motherboard)!.SocketType)
			.Include(c => (c as Motherboard)!.FormFactor)
			.Include(c => (c as Motherboard)!.SupportedMemory)
			.Include(c => (c as Ram)!.MemoryType)
			.Include(c => (c as PowerSupply)!.FormFactor)
			.Include(c => (c as PcCase)!.MaxMotherboardSize)
			.Include(c => (c as Storage)!.StorageType)
			.Include(c => (c as Cooler)!.CoolerType)
			.Include(c => (c as Cooler)!.SupportedSockets)

			.SingleOrDefaultAsync();
}
