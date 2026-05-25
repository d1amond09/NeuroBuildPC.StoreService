using Google.GenAI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NeuroBuildPC.StoreService.Application.Common.Dtos;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Domain.Aggregates;
using NeuroBuildPC.StoreService.Domain.Components;
using OpenRouter.NET;
using OpenRouter.NET.Models;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;

namespace NeuroBuildPC.StoreService.Infrastructure.Ai;

public class AiCompatibilityService(IServiceScopeFactory scopeFactory, IHttpClientFactory httpClientFactory) : ICompatibilityAiService
{
	public async Task<CompatibilityResultDto> AnalyzeBuildAsync(PcBuild build, CancellationToken ct = default)
	{
		using var scope = scopeFactory.CreateScope();
		var db = scope.ServiceProvider.GetRequiredService<Common.Persistence.AppDbContext>();
		var config = await db.AiConfigurations.FirstOrDefaultAsync(ct);
		if (config == null || string.IsNullOrWhiteSpace(config.ApiKey))
			return CreateErrorResult("AI is not configured.");

		//var client = new Client(null, config.ApiKey);
		var prompt = PrepareTechnicalPrompt(build);

		var httpClient = httpClientFactory.CreateClient("OpenRouterClient");

		var openRouterOptions = new OpenRouterClientOptions
		{
			ApiKey = config.ApiKey,
			HttpClient = httpClient
		};

		using var client = new OpenRouterClient(openRouterOptions);

		var request = new ChatCompletionRequest
		{
			Model = config.ModelName,
			Messages =
			[
				Message.FromUser(prompt)
			],
			Temperature = 0.1f,
		};

		var response = await client.CreateChatCompletionAsync(request, ct);

		var rawContent = response.GetContent() ?? "[]";
		return ParseAiResponse(rawContent);
	}

	private string PrepareTechnicalPrompt(PcBuild build)
	{
		var sb = new StringBuilder();
		sb.AppendLine("Ты — профессиональный сборщик ПК и инженер-схемотехник. Проанализируй конфигурацию на физическую совместимость, требования к питанию и баланс производительности. Отвечай строго на русском языке.");
		sb.AppendLine("КОМПЛЕКТУЮЩИЕ И ИХ ХАРАКТЕРИСТИКИ:");

		foreach (var component in build.GetAllComponents())
		{
			sb.Append($"- {component.ComponentType}: \"{component.Name}\" | ");

			switch (component)
			{
				case Cpu c:
					sb.AppendLine($"Сокет: {c.SocketType?.Name}, Поддержка памяти: {c.SupportedMemory?.Name}, TDP: {c.TdpWattage}W, Ядра/Потоки: {c.Cores}/{c.Threads}, Встройка: {(c.HasIntegratedGraphics ? "Да" : "Нет")}");
					break;
				case Motherboard m:
					sb.AppendLine($"Сокет: {m.SocketType?.Name}, Форм-фактор: {m.FormFactor?.Name}, Макс. память: {m.MaxMemoryCapacityGB}GB, Слотов M.2: {m.M2Slots}");
					break;
				case Storage s:
					sb.AppendLine($"Накопитель (ID: {s.Id}). Тип: {s.StorageType?.Name}, Объем: {s.CapacityGB}GB");
					break;
				case Gpu g:
					sb.AppendLine($"Видеопамять: {g.VideoMemoryGB}GB, Длина: {g.LengthMm}мм, TDP: {g.TdpWattage}W, Рек. БП: {g.RecommendedPsuWattage}W");
					break;
				case Ram r:
					sb.AppendLine($"Тип памяти: {r.MemoryType?.Name}, Объем: {r.TotalCapacityGB}GB, Модулей: {r.ModulesCount}, Частота: {r.SpeedMHz}MHz");
					break;
				case PowerSupply p:
					sb.AppendLine($"Мощность: {p.Wattage}W, Форм-фактор: {p.FormFactor?.Name}, Сертификат: {p.EfficiencyRating}");
					break;
				case PcCase c:
					sb.AppendLine($"Макс. Форм-фактор мат. платы: {c.MaxMotherboardSize?.Name}, Макс. длина GPU: {c.MaxGpuLengthMm}мм, Макс. высота кулера: {c.MaxCpuCoolerHeightMm}мм");
					break;
				case Cooler c:
					var sockets = c.SupportedSockets != null ? string.Join(", ", c.SupportedSockets.Select(s => s.Name)) : "Не указано";
					sb.AppendLine($"Отвод тепла (Max TDP): {c.MaxCoolingTdpW}W, Тип: {c.CoolerType?.Name}, Высота: {c.HeightMm}мм, Поддерживаемые сокеты: [{sockets}]");
					break;
				default:
					sb.AppendLine($"Доп. данные отсутствуют");
					break;
			}
		}

		sb.AppendLine(@"
		КРИТИЧЕСКИ ВАЖНЫЕ ПРАВИЛА:
		1. ЭТО МОЖЕТ БЫТЬ НЕПОЛНАЯ СБОРКА. Не пиши 'isCompatible': false и не снижай оценку только из-за того, что отсутствует процессор, материнская плата, блок питания и т.д. Оценивай совместимость ТОЛЬКО тех компонентов, которые присутствуют в списке. Если передан всего 1 компонент — сборка совместима на 100%.
    
		2. ФИЗИЧЕСКАЯ СОВМЕСТИМОСТЬ (Критично!): 
		   - СЛОТЫ НАКОПИТЕЛЕЙ: Посчитай количество накопителей с типом 'M.2' (или NVMe). Сравни их количество с параметром 'Слотов M.2' у Материнской платы. Если накопителей M.2 больше, чем слотов на плате — это КРИТИЧЕСКАЯ ошибка (isCompatible = false).
		   - Сравни ""Сокет"" у Процессора и Материнской платы (должны точно совпадать).
		   - Сравни ""Тип памяти"" у RAM и Материнской платы / Процессора.
		   - Сравни ""Длину"" Видеокарты (GPU) и ""Макс. длину GPU"" у Корпуса (GPU должна быть меньше).
		   - Сравни ""Высоту"" Кулера и ""Макс. высоту кулера"" у Корпуса.
		   - Проверь, влезает ли ""Форм-фактор"" Материнской платы в Корпус (Mini-ITX < Micro-ATX < ATX < E-ATX).
		   - Проверь, есть ли ""Сокет"" материнской платы в списке ""Поддерживаемых сокетов"" Кулера.

		2. ПИТАНИЕ И ОХЛАЖДЕНИЕ: 
		   - Сложи TDP процессора и видеокарты (+50W на остальное). Сравни с ""Мощностью"" Блока питания (должен быть запас минимум 20-30%).
		   - Сравни TDP процессора с ""Отводом тепла"" Кулера (Кулер должен быть мощнее).

		3. ОЦЕНКА БОТЛНЕКОВ: Оцени баланс процессора и видеокарты (например, слабый процессор + мощная видеокарта).

		ФОРМАТ ОТВЕТА: Только JSON объект. Никакого текста до или после. Не используй markdown (символы ```).
		{
		  ""isCompatible"": boolean (true если нет критических физических проблем),
		  ""compatibilityScore"": double (от 0.0 до 1.0, где 1.0 - идеально сбалансированная сборка),
		  ""positiveNotes"": [""строка (что хорошо подобрано)""],
		  ""potentialIssues"": [""строка (критические ошибки, например: видеокарта не влезет в корпус, разные сокеты, слабый БП)""],
		  ""recommendations"": ""строка (как улучшить сборку)""
		}");

		return sb.ToString();
	}

	private CompatibilityResultDto ParseAiResponse(string text)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(text)) return CreateErrorResult("Failed to parse.");

			var cleanJson = text.Replace("```json", "").Replace("```", "").Trim();

			return JsonSerializer.Deserialize<CompatibilityResultDto>(cleanJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
				?? CreateErrorResult("Failed to parse.");
		}
		catch
		{
			return CreateErrorResult("Parse error.");
		}
	}

	private CompatibilityResultDto CreateErrorResult(string message) => new()
	{
		IsCompatible = false,
		CompatibilityScore = 0,
		PotentialIssues = { message },
		Recommendations = ""
	};
}