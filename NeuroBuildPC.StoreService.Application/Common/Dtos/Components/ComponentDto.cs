using System;
using System.Collections.Generic;
using System.Text;

namespace NeuroBuildPC.StoreService.Application.Common.Dtos.Components;

public record ComponentDto(Guid Id, string Name, string ManufacturerName, decimal Price, string ImageUrl, string ComponentType);
