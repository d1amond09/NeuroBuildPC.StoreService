namespace NeuroBuildPC.StoreService.Infrastructure.Common.Configurations;

public class LlmSettings
{
	public string ActiveProvider { get; set; } = null!;
	public GeminiSettings Gemini { get; set; } = null!;
}
