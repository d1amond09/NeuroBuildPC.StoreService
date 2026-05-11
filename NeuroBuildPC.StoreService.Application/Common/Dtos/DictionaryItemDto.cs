namespace NeuroBuildPC.StoreService.Application.Common.Dtos;

public record DictionaryItemDto(Guid Id, string Name);
public record CreateDictionaryItemDto(string Name);
public record UpdateDictionaryItemDto(string Name);
