using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.Motherboard.Queries.GetMotherboards;

public record GetMotherboardsQuery(MotherboardParameters Parameters) : IRequest<(IEnumerable<MotherboardSummaryDto> Items, MetaData MetaData)>;