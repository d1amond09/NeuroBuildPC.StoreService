using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos;

namespace NeuroBuildPC.StoreService.Application.UseCases.Dictionaries.Queries.GetDictionaryItems;

public record GetDictionaryItemsQuery(string DictionaryType) : IRequest<IEnumerable<DictionaryItemDto>>;