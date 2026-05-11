using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.Common.Commands.CreateComponent;

public record CreateComponentCommand(CreateComponentBaseDto Dto) : IRequest<ComponentDetailsDto>;
