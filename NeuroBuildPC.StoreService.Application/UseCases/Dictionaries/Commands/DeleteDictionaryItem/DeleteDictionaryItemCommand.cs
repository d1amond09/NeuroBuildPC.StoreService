using MediatR;

namespace NeuroBuildPC.StoreService.Application.UseCases.Dictionaries.Commands.DeleteDictionaryItem;

public record DeleteDictionaryItemCommand(string DictionaryType, Guid Id) : IRequest<bool>;
