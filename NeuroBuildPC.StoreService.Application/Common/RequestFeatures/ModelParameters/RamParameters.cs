namespace NeuroBuildPC.StoreService.Application.Common.RequestFeatures.ModelParameters;

public class RamParameters : ComponentParameters 
{ 
	public Guid? MemoryTypeId { get; set; }
	public int? MinCapacityGB { get; set; }
	public RamParameters() => OrderBy = "name";
}
