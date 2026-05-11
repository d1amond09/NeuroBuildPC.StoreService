namespace NeuroBuildPC.StoreService.Domain.Common.Dictionaries;

public class MemoryType : DictionaryEntity
{
	public MemoryType(string name) { Name = name; }
	protected MemoryType() : base() { }
}