using Microsoft.EntityFrameworkCore;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;
using NeuroBuildPC.StoreService.Domain.Common;
using NeuroBuildPC.StoreService.Domain.Components;
using NeuroBuildPC.StoreService.Infrastructure.Common.Persistence;
using NeuroBuildPC.StoreService.Infrastructure.Common.Persistence.Extensions;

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


	public async Task<PagedList<PcComponent>> GetAllAsync(ComponentParameters p, bool trackChanges)
	{
		var items = FindAll(trackChanges)
			.Include(c => c.Manufacturer)
			.AsQueryable();

		var filtered = items.FilterBase(p).Search(p.SearchTerm).Sort(p.OrderBy);

		return await PagedList<PcComponent>.ToPagedListAsync(filtered, p.PageNumber, p.PageSize);
	}
}
