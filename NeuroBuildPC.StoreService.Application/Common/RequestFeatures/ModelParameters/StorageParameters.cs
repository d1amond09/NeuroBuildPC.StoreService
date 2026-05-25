namespace NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

public class StorageParameters : ComponentParameters 
{
	public Guid? StorageTypeId { get; set; }
	public StorageParameters() => OrderBy = "name";
}
