using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos;

namespace NeuroBuildPC.StoreService.Application.UseCases.Dictionaries.Commands.CreateDictionaryItem;

public record CreateDictionaryItemCommand(string DictionaryType, string Name) : IRequest<DictionaryItemDto>;
