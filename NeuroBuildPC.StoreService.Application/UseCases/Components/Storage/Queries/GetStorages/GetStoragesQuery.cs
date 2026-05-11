using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.Storage.Queries.GetStorages;

public record GetStoragesQuery(StorageParameters Parameters) : IRequest<(IEnumerable<StorageSummaryDto> Items, MetaData MetaData)>;
