using NeuroBuildPC.StoreService.Domain.Aggregates;

namespace NeuroBuildPC.StoreService.Application.Common.Interfaces;

public interface IPcBuildRepository
{
	Task<PcBuild?> GetBuildAsync(Guid id, bool trackChanges);
	void CreateBuild(PcBuild build);
	void DeleteBuild(PcBuild build);
}
