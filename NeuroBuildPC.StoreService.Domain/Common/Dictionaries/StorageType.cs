namespace NeuroBuildPC.StoreService.Domain.Common.Dictionaries;

public class StorageType : DictionaryEntity
{
	public StorageType(string name) { Name = name; }
	protected StorageType() : base() { }
}