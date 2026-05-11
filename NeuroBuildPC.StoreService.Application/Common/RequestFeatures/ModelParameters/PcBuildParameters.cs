namespace NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

public class PcBuildParameters : RequestParameters
{
	public Guid? UserId { get; set; }
	public string? SearchTerm { get; set; }
	public PcBuildParameters() => OrderBy = "createdAt desc"; 
}
