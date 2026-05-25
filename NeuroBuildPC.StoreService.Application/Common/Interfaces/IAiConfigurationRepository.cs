using NeuroBuildPC.StoreService.Domain.Aggregates;

namespace NeuroBuildPC.StoreService.Application.Common.Interfaces;

public interface IAiConfigurationRepository
{
	Task<AiConfiguration?> GetConfigurationAsync(bool trackChanges);
	void CreateConfiguration(AiConfiguration configuration);
}
