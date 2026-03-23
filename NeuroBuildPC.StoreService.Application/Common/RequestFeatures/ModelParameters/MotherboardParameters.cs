namespace NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

public class MotherboardParameters : ComponentParameters
{
	public Guid? SocketTypeId { get; set; }
	public Guid? FormFactorId { get; set; }
	public MotherboardParameters() => OrderBy = "name";
}
