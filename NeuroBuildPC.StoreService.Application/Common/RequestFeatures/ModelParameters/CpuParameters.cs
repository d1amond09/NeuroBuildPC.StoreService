namespace NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

public class CpuParameters : ComponentParameters
{
	public Guid? SocketTypeId { get; set; }
	public int? MinCores { get; set; }
	public CpuParameters() => OrderBy = "name";
}
