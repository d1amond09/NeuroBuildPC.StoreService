namespace NeuroBuildPC.StoreService.Domain.Common.Constants;

public static class DictionaryTypes
{
	public const string Manufacturers = "manufacturers";
	public const string MemoryTypes = "memorytypes";
	public const string FormFactors = "formfactors";
	public const string SocketTypes = "sockettypes";
	public const string StorageTypes = "storagetypes";
	public const string CoolerTypes = "coolertypes";

	public static bool IsValid(string type) => type.ToLower() switch
	{
		Manufacturers or MemoryTypes or FormFactors or SocketTypes or StorageTypes or CoolerTypes => true,
		_ => false
	};
}