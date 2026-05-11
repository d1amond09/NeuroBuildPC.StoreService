using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.Ram.Queries.GetRams;

public record GetRamsQuery(RamParameters Parameters) : IRequest<(IEnumerable<RamSummaryDto> Items, MetaData MetaData)>;