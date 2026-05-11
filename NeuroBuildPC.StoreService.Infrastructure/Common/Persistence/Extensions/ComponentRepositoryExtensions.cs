using NeuroBuildPC.StoreService.Application.Common.RequestFeatures;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;
using NeuroBuildPC.StoreService.Domain.Common;
using NeuroBuildPC.StoreService.Domain.Components;
using NeuroBuildPC.StoreService.Infrastructure.Common.Persistence.Extensions.Utility;
using System.Linq.Dynamic.Core;

namespace NeuroBuildPC.StoreService.Infrastructure.Common.Persistence.Extensions;

public static class ComponentRepositoryExtensions
{
	public static IQueryable<T> FilterBase<T>(this IQueryable<T> items, ComponentParameters p) where T : PcComponent =>
		items.Where(c => c.Price >= p.MinPrice && c.Price <= p.MaxPrice &&
					(p.ManufacturerId == null || c.ManufacturerId == p.ManufacturerId));

	public static IQueryable<T> Search<T>(this IQueryable<T> items, string? term) where T : PcComponent =>
		string.IsNullOrWhiteSpace(term) ? items : items.Where(c => c.Name.ToLower().Contains(term.Trim().ToLower()));

	public static IQueryable<T> Sort<T>(this IQueryable<T> items, string? orderBy) where T : PcComponent
	{
		if (string.IsNullOrWhiteSpace(orderBy)) return items.OrderBy(c => c.Name);
		var query = OrderQueryBuilder.CreateOrderQuery<T>(orderBy);
		return string.IsNullOrWhiteSpace(query) ? items.OrderBy(c => c.Name) : items.OrderBy(query);
	}

	public static async Task<PagedList<T>> ToSearchedSortedPagedListAsync<T>(this IQueryable<T> items, ComponentParameters p) where T : PcComponent
	{
		var result = items.Search(p.SearchTerm).Sort(p.OrderBy);
		return await PagedList<T>.ToPagedListAsync(result, p.PageNumber, p.PageSize);
	}

	public static IQueryable<Cpu> Filter(this IQueryable<Cpu> items, CpuParameters p) =>
		items.FilterBase(p).Where(c => p.SocketTypeId == null || c.SocketTypeId == p.SocketTypeId);

	public static IQueryable<Motherboard> Filter(this IQueryable<Motherboard> items, MotherboardParameters p) =>
		items.FilterBase(p).Where(c => (p.SocketTypeId == null || c.SocketTypeId == p.SocketTypeId) &&
									   (p.FormFactorId == null || c.FormFactorId == p.FormFactorId));

	public static IQueryable<Gpu> Filter(this IQueryable<Gpu> items, GpuParameters p) =>
		items.FilterBase(p).Where(c => p.MinVramGB == null || c.VideoMemoryGB >= p.MinVramGB);

	public static IQueryable<Ram> Filter(this IQueryable<Ram> items, RamParameters p) =>
		items.FilterBase(p).Where(c => (p.MemoryTypeId == null || c.MemoryTypeId == p.MemoryTypeId) &&
									   (p.MinCapacityGB == null || c.TotalCapacityGB >= p.MinCapacityGB));

	public static IQueryable<PowerSupply> Filter(this IQueryable<PowerSupply> items, PsuParameters p) =>
		items.FilterBase(p).Where(c => (p.MinWattage == null || c.Wattage >= p.MinWattage) &&
									   (p.FormFactorId == null || c.FormFactorId == p.FormFactorId));

	public static IQueryable<PcCase> Filter(this IQueryable<PcCase> items, CaseParameters p) =>
		items.FilterBase(p).Where(c => p.MaxMotherboardSizeId == null || c.MaxMotherboardSizeId == p.MaxMotherboardSizeId);

	public static IQueryable<Storage> Filter(this IQueryable<Storage> items, StorageParameters p) =>
		items.FilterBase(p).Where(c => p.StorageTypeId == null || c.StorageTypeId == p.StorageTypeId);

	public static IQueryable<Cooler> Filter(this IQueryable<Cooler> items, CoolerParameters p) =>
		items.FilterBase(p).Where(c => p.SocketTypeId == null || c.SupportedSockets.Any(s => s.Id == p.SocketTypeId));
}
