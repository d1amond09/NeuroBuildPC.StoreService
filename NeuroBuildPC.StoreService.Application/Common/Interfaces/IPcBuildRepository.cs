using NeuroBuildPC.StoreService.Application.Common.RequestFeatures;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;
using NeuroBuildPC.StoreService.Domain.Aggregates;

namespace NeuroBuildPC.StoreService.Application.Common.Interfaces;

public interface IPcBuildRepository
{
	Task<PagedList<PcBuild>> GetBuildsAsync(PcBuildParameters p, bool trackChanges);
	Task<PcBuild?> GetBuildAsync(Guid id, bool trackChanges);
	void CreateBuild(PcBuild build);
	void DeleteBuild(PcBuild build);
}
