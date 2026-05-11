using NeuroBuildPC.StoreService.Domain.Common;

namespace NeuroBuildPC.StoreService.Application.Common.Interfaces;

public interface IPcComponentRepository
{
	Task<PcComponent?> GetByIdAsync(Guid id, bool trackChanges);
	void Delete(PcComponent component);
	void Create(PcComponent component);
}
