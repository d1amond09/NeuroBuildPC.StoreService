using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.CPUs.Queries.GetCpus;

public record GetCpusQuery(CpuParameters Parameters) : IRequest<(IEnumerable<CpuSummaryDto> Items, MetaData MetaData)>;
