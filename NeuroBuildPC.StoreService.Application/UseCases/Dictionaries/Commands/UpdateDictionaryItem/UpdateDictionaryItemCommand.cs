using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeuroBuildPC.StoreService.Application.UseCases.Dictionaries.Commands.UpdateDictionaryItem;

public record UpdateDictionaryItemCommand(string DictionaryType, Guid Id, string Name) : IRequest<bool>;
