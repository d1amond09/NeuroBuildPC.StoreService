using Microsoft.EntityFrameworkCore;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Domain.Common;
using NeuroBuildPC.StoreService.Domain.Common.Constants;
using NeuroBuildPC.StoreService.Domain.Common.Dictionaries;
using NeuroBuildPC.StoreService.Infrastructure.Common.Persistence;

namespace NeuroBuildPC.StoreService.Infrastructure.Components.Dictionaries.Persistence;

public class DictionaryRepository(AppDbContext context) : IDictionaryRepository
{
	public async Task<IEnumerable<DictionaryEntity>> GetAllAsync(string dictionaryType, bool trackChanges)
	{
		return await GetQuery(dictionaryType, trackChanges).OrderBy(e => e.Name).ToListAsync();
	}

	public async Task<DictionaryEntity?> GetByIdAsync(string dictionaryType, Guid id)
	{
		return await GetQuery(dictionaryType, true).FirstOrDefaultAsync(e => e.Id == id);
	}

	public async Task AddAsync(DictionaryEntity entity)
	{
		await context.AddAsync(entity);
	}

	public void Remove(DictionaryEntity entity)
	{
		context.Remove(entity);
	}

	private IQueryable<DictionaryEntity> GetQuery(string type, bool trackChanges) => type.ToLower() switch
	{
		DictionaryTypes.Manufacturers => trackChanges ? context.Manufacturers : context.Manufacturers.AsNoTracking(),
		DictionaryTypes.SocketTypes => trackChanges ? context.SocketTypes : context.SocketTypes.AsNoTracking(),
		DictionaryTypes.MemoryTypes => trackChanges ? context.MemoryTypes : context.MemoryTypes.AsNoTracking(),
		DictionaryTypes.FormFactors => trackChanges ? context.FormFactors : context.FormFactors.AsNoTracking(),
		DictionaryTypes.StorageTypes => trackChanges ? context.StorageTypes : context.StorageTypes.AsNoTracking(),
		DictionaryTypes.CoolerTypes => trackChanges ? context.CoolerTypes : context.CoolerTypes.AsNoTracking(),
		_ => throw new NotSupportedException($"Справочник '{type}' не поддерживается.")
	};
}
