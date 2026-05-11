using NeuroBuildPC.StoreService.Domain.Common;

namespace NeuroBuildPC.StoreService.Application.Common.Interfaces;

public interface IDictionaryRepository
{
	Task<IEnumerable<DictionaryEntity>> GetAllAsync(string dictionaryType, bool trackChanges);
	Task<DictionaryEntity?> GetByIdAsync(string dictionaryType, Guid id);
	Task AddAsync(DictionaryEntity entity);
	void Remove(DictionaryEntity entity);
}
