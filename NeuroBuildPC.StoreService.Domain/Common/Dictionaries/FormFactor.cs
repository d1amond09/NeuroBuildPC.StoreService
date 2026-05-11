namespace NeuroBuildPC.StoreService.Domain.Common.Dictionaries;

public class FormFactor : DictionaryEntity
{
	public FormFactor(string name) { Name = name; }
	protected FormFactor() : base() { }
}