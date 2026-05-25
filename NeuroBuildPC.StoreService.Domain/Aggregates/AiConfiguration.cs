using NeuroBuildPC.StoreService.Domain.Common;

namespace NeuroBuildPC.StoreService.Domain.Aggregates;

public class AiConfiguration : BaseEntity
{
	public string ModelName { get; private set; }
	public string ApiKey { get; private set; }

	public AiConfiguration(string modelName, string apiKey) : base()
	{
		ModelName = modelName;
		ApiKey = apiKey;
	}

	protected AiConfiguration() { }

	public void Update(string modelName, string apiKey)
	{
		ModelName = modelName;
		ApiKey = apiKey;
	}
}