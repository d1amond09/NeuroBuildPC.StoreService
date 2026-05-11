using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.Cooler.Queries.GetCoolers;

public record GetCoolersQuery(CoolerParameters Parameters) : IRequest<(IEnumerable<CoolerSummaryDto> Items, MetaData MetaData)>;

