using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.CPUs.Commands.CreateCpu;

public record CreateCpuCommand(string Name, Guid ManufacturerId, decimal Price, Guid SocketTypeId, int Cores, int Tdp) : IRequest<CpuDto>;
