using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.Common.Queries.GetAllComponents;

public record GetAllComponentsQuery(ComponentParameters Parameters) : IRequest<(IEnumerable<ComponentSummaryDto> Items, MetaData MetaData)>;
