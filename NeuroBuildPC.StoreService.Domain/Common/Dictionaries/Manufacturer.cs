namespace NeuroBuildPC.StoreService.Domain.Common.Dictionaries;

public class Manufacturer : DictionaryEntity
{
	public Manufacturer(string name) { Name = name; }
	protected Manufacturer() : base() { }
}
