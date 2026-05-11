using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos;

namespace NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.CreatePcBuild;

public record CreatePcBuildCommand(string Name, Guid UserId) : IRequest<PcBuildDetailsDto>;
