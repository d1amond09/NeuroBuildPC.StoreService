using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Domain.Aggregates;
using NeuroBuildPC.StoreService.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;

namespace NeuroBuildPC.StoreService.Infrastructure.Ai.Persistence;

public class AiConfigurationRepository(AppDbContext db) : RepositoryBase<AiConfiguration>(db), IAiConfigurationRepository
{
	public async Task<AiConfiguration?> GetConfigurationAsync(bool trackChanges) =>
		await FindAll(trackChanges).FirstOrDefaultAsync();

	public void CreateConfiguration(AiConfiguration configuration) => Create(configuration);
}
