using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.PowerSupply.Queries.GetPowerSupplies;

public record GetPowerSuppliesQuery(PsuParameters Parameters) : IRequest<(IEnumerable<PowerSupplySummaryDto> Items, MetaData MetaData)>;