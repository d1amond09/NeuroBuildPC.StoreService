using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeuroBuildPC.StoreService.Application.UseCases.PcBuilds.Commands.AddComponentToBuild;

public record AddComponentToBuildCommand(Guid BuildId, Guid ComponentId) : IRequest<bool>;
