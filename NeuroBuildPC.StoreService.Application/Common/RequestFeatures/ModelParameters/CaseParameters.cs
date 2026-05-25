namespace NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

public class CaseParameters : ComponentParameters 
{
	public Guid? MaxMotherboardSizeId { get; set; }
	public CaseParameters() => OrderBy = "name";
}
