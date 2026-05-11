using System;
using System.Collections.Generic;
using System.Text;

namespace NeuroBuildPC.StoreService.Application.Common.Dtos;

public record CompatibilityResultDto
{
	public bool IsCompatible { get; init; }
	public double CompatibilityScore { get; init; }
	public List<string> PositiveNotes { get; init; } = [];
	public List<string> PotentialIssues { get; init; } = [];
	public string Recommendations { get; init; } = null!;
}
