using NeuroBuildPC.StoreService.Application.Common.RequestFeatures;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;
using NeuroBuildPC.StoreService.Domain.Common;

namespace NeuroBuildPC.StoreService.Application.Common.Interfaces;

public interface IPcComponentRepository
{
	Task<PcComponent?> GetByIdAsync(Guid id, bool trackChanges);
	Task<PagedList<PcComponent>> GetAllAsync(ComponentParameters p, bool trackChanges);
	void Delete(PcComponent component);
	void Create(PcComponent component);
}
