namespace NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

public class GpuParameters : ComponentParameters 
{ 
	public int? MinVramGB { get; set; }
	public GpuParameters() => OrderBy = "name";
}

