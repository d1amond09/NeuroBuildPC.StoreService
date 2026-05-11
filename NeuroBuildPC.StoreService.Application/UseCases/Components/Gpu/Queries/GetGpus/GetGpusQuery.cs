using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.Gpu.Queries.GetGpus;

public record GetGpusQuery(GpuParameters Parameters) : IRequest<(IEnumerable<GpuSummaryDto> Items, MetaData MetaData)>;
