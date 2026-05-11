using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.PcCase.Queries.GetCases;

public record GetCasesQuery(CaseParameters Parameters) : IRequest<(IEnumerable<PcCaseSummaryDto> Items, MetaData MetaData)>;
