using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;
using NeuroBuildPC.StoreService.Domain.Aggregates;
using NeuroBuildPC.StoreService.Infrastructure.Common.Persistence.Extensions.Utility;
using System.Linq.Dynamic.Core;

namespace NeuroBuildPC.StoreService.Infrastructure.Common.Persistence.Extensions;

public static class RepositoryPcBuildExtensions
{
	public static IQueryable<PcBuild> Filter(this IQueryable<PcBuild> builds, PcBuildParameters p) =>
		builds.Where(b => (p.UserId == null || b.UserId == p.UserId) && !b.IsOrdered);

	public static IQueryable<PcBuild> Search(this IQueryable<PcBuild> builds, string? searchTerm)
	{
		if (string.IsNullOrWhiteSpace(searchTerm)) return builds;
		var lowerTerm = searchTerm.Trim().ToLower();
		return builds.Where(b => b.BuildName.ToLower().Contains(lowerTerm));
	}

	public static IQueryable<PcBuild> Sort(this IQueryable<PcBuild> items, string? orderBy)
	{
		if (string.IsNullOrWhiteSpace(orderBy)) return items.OrderBy(c => c.Name);
		var query = OrderQueryBuilder.CreateOrderQuery<PcBuild>(orderBy);
		return string.IsNullOrWhiteSpace(query) ? items.OrderBy(c => c.Name) : items.OrderBy(query);
	}
}