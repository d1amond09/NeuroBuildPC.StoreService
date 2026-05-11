using MediatR;
using Microsoft.EntityFrameworkCore;
using NeuroBuildPC.StoreService.Application.Common.Dtos;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.UseCases.Dictionaries.Commands.CreateDictionaryItem;
using NeuroBuildPC.StoreService.Application.UseCases.Dictionaries.Commands.DeleteDictionaryItem;
using NeuroBuildPC.StoreService.Application.UseCases.Dictionaries.Commands.UpdateDictionaryItem;
using NeuroBuildPC.StoreService.Application.UseCases.Dictionaries.Queries.GetDictionaryItems;
using NeuroBuildPC.StoreService.Domain.Common;
using NeuroBuildPC.StoreService.Domain.Common.Constants;
using NeuroBuildPC.StoreService.Domain.Common.Dictionaries;

namespace NeuroBuildPC.StoreService.Application.UseCases.Dictionaries.Handlers;

public class GenericDictionaryHandler(IRepositoryManager repository) : IRequestHandler<GetDictionaryItemsQuery, IEnumerable<DictionaryItemDto>>,
									  IRequestHandler<CreateDictionaryItemCommand, DictionaryItemDto>,
									  IRequestHandler<UpdateDictionaryItemCommand, bool>,
									  IRequestHandler<DeleteDictionaryItemCommand, bool>
{
	private readonly IRepositoryManager _repository = repository;

	public async Task<IEnumerable<DictionaryItemDto>> Handle(GetDictionaryItemsQuery request, CancellationToken ct)
	{
		ValidateDictionaryType(request.DictionaryType);
		var items = await _repository.Dictionary.GetAllAsync(request.DictionaryType, false);
		return items.Select(i => new DictionaryItemDto(i.Id, i.Name));
	}

	public async Task<DictionaryItemDto> Handle(CreateDictionaryItemCommand request, CancellationToken ct)
	{
		ValidateDictionaryType(request.DictionaryType);
		var entity = CreateEntityInstance(request.DictionaryType, request.Name);

		await _repository.Dictionary.AddAsync(entity);
		await _repository.SaveAsync();

		return new DictionaryItemDto(entity.Id, entity.Name);
	}

	public async Task<bool> Handle(UpdateDictionaryItemCommand request, CancellationToken ct)
	{
		ValidateDictionaryType(request.DictionaryType);
		var entity = await _repository.Dictionary.GetByIdAsync(request.DictionaryType, request.Id);

		if (entity == null) return false;

		//TODO: adminId - guid
		entity.UpdateName(request.Name, Guid.NewGuid());
		await _repository.SaveAsync();
		return true;
	}

	public async Task<bool> Handle(DeleteDictionaryItemCommand request, CancellationToken ct)
	{
		ValidateDictionaryType(request.DictionaryType);
		var entity = await _repository.Dictionary.GetByIdAsync(request.DictionaryType, request.Id);

		if (entity == null) return false;

		_repository.Dictionary.Remove(entity);
		await _repository.SaveAsync();
		return true;
	}

	private void ValidateDictionaryType(string type)
	{
		if (!DictionaryTypes.IsValid(type))
			throw new NotSupportedException($"Тип справочника '{type}' не поддерживается.");
	}

	private DictionaryEntity CreateEntityInstance(string type, string name) => type.ToLower() switch
	{
		DictionaryTypes.Manufacturers => new Manufacturer(name),
		DictionaryTypes.MemoryTypes => new MemoryType(name),
		DictionaryTypes.FormFactors => new FormFactor(name),
		DictionaryTypes.SocketTypes => new SocketType(name),
		DictionaryTypes.StorageTypes => new StorageType(name),
		DictionaryTypes.CoolerTypes => new CoolerType(name),
		_ => throw new InvalidOperationException()
	};
}
