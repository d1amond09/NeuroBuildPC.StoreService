namespace NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

public class PsuParameters : ComponentParameters 
{
	public int? MinWattage { get; set; }
	public Guid? FormFactorId { get; set; }
	public PsuParameters() => OrderBy = "name";
}
