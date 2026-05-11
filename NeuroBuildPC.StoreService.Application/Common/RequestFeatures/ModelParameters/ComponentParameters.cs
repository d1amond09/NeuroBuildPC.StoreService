namespace NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

public abstract class ComponentParameters : RequestParameters
{
	public decimal? MinPrice { get; set; } = 0;
	public decimal? MaxPrice { get; set; } = decimal.MaxValue;
	public string? SearchTerm { get; set; }
	public Guid? ManufacturerId { get; set; }
}
