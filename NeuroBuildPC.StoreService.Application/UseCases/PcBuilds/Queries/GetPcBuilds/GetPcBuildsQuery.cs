using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures;
using NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

namespace NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Queries.GetPcBuilds;

public record GetPcBuildsQuery(PcBuildParameters Parameters)
	: IRequest<(IEnumerable<PcBuildSummaryDto> Items, MetaData MetaData)>;