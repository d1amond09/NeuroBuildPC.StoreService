namespace NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

public abstract class ComponentParameters : RequestParameters
{
	public decimal? MinPrice { get; set; }
	public decimal? MaxPrice { get; set; }
	public string? SearchTerm { get; set; }
	public Guid? ManufacturerId { get; set; }
}
