using Google.GenAI;
using Google.GenAI.Types;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Options;
using NeuroBuildPC.StoreService.Application.Common.Dtos;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Domain.Aggregates;
using NeuroBuildPC.StoreService.Infrastructure.Common.Configurations;
using System.Text.Json;

namespace NeuroBuildPC.StoreService.Infrastructure.Ai;

public class GeminiCompatibilityService : ICompatibilityAiService
{
	private readonly Client _client;
	private readonly GeminiSettings _settings;

	public GeminiCompatibilityService(IOptions<LlmSettings> options)
	{
		_settings = options.Value.Gemini;
		_client = new Client(null, _settings.ApiKey);
	}

	public async Task<CompatibilityResultDto> AnalyzeBuildAsync(PcBuild build, CancellationToken ct = default)
	{
		var prompt = PrepareTechnicalPrompt(build);

		var response = await _client.Models.GenerateContentAsync(
			model: _settings.ModelName,
			contents: prompt,
			config: new()
			{
				ResponseMimeType = "application/json",
				Temperature = 0.1
			},
			cancellationToken: ct);
		var rawText = response.Candidates?[0]?.Content?.Parts?[0].Text ?? string.Empty;

		return ParseAiResponse(rawText);
	}

	private string PrepareTechnicalPrompt(PcBuild build)
	{
		var components = build.GetAllComponents()
			.Select(c => $"- {c.ComponentType}: {c.Name} (Характеристики: {JsonSerializer.Serialize(c.AdditionalSpecifications)})");

		return $@"
            Ты — ведущий инженер по сборке ПК. Проанализируй конфигурацию на физическую совместимость и техническую сбалансированность.
            
            КОМПЛЕКТУЮЩИЕ:
            {string.Join("\n", components)}

            ЗАДАЧА:
            1. Проверь совместимость (сокеты, слоты памяти, мощность БП, габариты корпуса).
            2. Оцени сбалансированность (нет ли слишком слабого процессора для мощной видеокарты).
            
            ФОРМАТ ОТВЕТА:
            Верни ТОЛЬКО JSON объект строго следующей структуры. Не пиши никакого лишнего текста до или после JSON.
            {{

			  ""isCompatible"": boolean,
              ""compatibilityScore"": double (от 0 до 1),
              ""positiveNotes"": [""строка""],
			  ""potentialIssues"": [""строка""],
			  ""recommendations"": ""текст с советами""
            }}
            ";
	}

	private CompatibilityResultDto ParseAiResponse(string rawText)
	{
		try
		{
			var cleanJson = rawText
				.Replace("```json", "")
				.Replace("```", "")
				.Trim();

			return JsonSerializer.Deserialize<CompatibilityResultDto>(cleanJson, new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			}) ?? CreateErrorResult("Не удалось десериализовать ответ ИИ.");
		}
		catch
		{
			return CreateErrorResult("Ошибка при разборе анализа нейросети.");
		}
	}

	private CompatibilityResultDto CreateErrorResult(string message) => new()
	{
		IsCompatible = false,
		CompatibilityScore = 0,
		PotentialIssues = { message },
		Recommendations = "Пожалуйста, проверьте спецификации вручную."
	};
}