namespace NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

public class CoolerParameters : ComponentParameters 
{
	public Guid? SocketTypeId { get; set; }
	public CoolerParameters() => OrderBy = "name";
}
