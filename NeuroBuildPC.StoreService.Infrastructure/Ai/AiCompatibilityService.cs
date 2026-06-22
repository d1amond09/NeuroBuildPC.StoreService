using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NeuroBuildPC.StoreService.Application.Common.Dtos;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Domain.Aggregates;
using NeuroBuildPC.StoreService.Domain.Components;
using OpenRouter.NET;
using OpenRouter.NET.Models;
using System.Text;
using System.Text.Json;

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
КРИТИЧЕСКИ ВАЖНЫЕ ПРАВИЛА АНАЛИЗА:

1. НЕПОЛНАЯ СБОРКА И ОТСУТСТВУЮЩИЕ КОМПЛЕКТУЮЩИЕ (ЖЕСТКОЕ ПРАВИЛО):
   - Пользователь собирает ПК постепенно. Отсутствие материнской платы, корпуса, БП, кулера или других деталей — это НОРМАЛЬНО и ожидаемо.
   - КАТЕГОРИЧЕСКИ ЗАПРЕЩЕНО писать в ""potentialIssues"" замечания об отсутствии деталей (например: 'нет материнской платы', 'отсутствует информация о корпусе', 'не указан кулер'). 
   - За отсутствие деталей НЕЛЬЗЯ снижать оценку ""compatibilityScore"" или ставить ""isCompatible"": false.
   - Если переданные детали (пусть даже их всего 2 или 3) не конфликтуют друг с другом напрямую, то сборка считается совместимой: ""isCompatible"" = true, а ""compatibilityScore"" должен быть высоким (0.95 - 1.0).
   - Все напоминания о том, какие детали еще нужно выбрать и на какие параметры обратить внимание, пиши ТОЛЬКО в поле ""recommendations"" как полезные советы.

2. ПРАВИЛА СРАВНЕНИЯ ПАРАМЕТРОВ (Будь предельно точен в математике):
   - Размеры: Деталь А помещается в деталь Б, только если размер А меньше или равен размеру Б. 
     * Например, если длина видеокарты 332 мм, а макс. длина в корпусе 392 мм, то 332 <= 392 — видеокарта отлично помещается. Это ПОЛОЖИТЕЛЬНЫЙ момент (запиши его в positiveNotes), а не проблема!
   - Накопители M.2: Посчитай количество накопителей M.2 (NVMe) в списке. Если оно больше, чем количество 'Слотов M.2' на материнской плате — это критическая ошибка. Если меньше или равно — всё в порядке.
   - Энергопотребление: Суммируй TDP процессора, TDP видеокарты и добавь 50W на остальные компоненты. Если эта сумма меньше мощности блока питания (с запасом в 20% и более) или общая мощность БП >= рекомендуемой мощности для GPU, то питания достаточно.
   - Охлаждение: Максимальный отвод тепла кулера (Max TDP) должен быть больше или равен TDP процессора.
   - Сокеты: Сокет процессора должен строго совпадать с сокетом материнской платы. Сокет материнской платы должен присутствовать в списке поддерживаемых сокетов кулера.
   - Форм-фактор плат: Материнская плата подходит для корпуса, если её форм-фактор равен или меньше поддерживаемого корпусом (Mini-ITX < Micro-ATX < ATX < E-ATX). Например, ATX плата не влезет в mATX корпус — это критическая ошибка.

3. ПРАВИЛА РАСЧЕТА СОВМЕСТИМОСТИ И ОЦЕНКИ (compatibilityScore):
   - Если обнаружена ХОТЯ БЫ ОДНА критическая несовместимость (из пункта 2) между присутствующими в списке деталями (например, разные сокеты процессора и материнской платы, материнская плата не влезает в корпус):
     * Поле ""isCompatible"" ОБЯЗАТЕЛЬНО должно принимать значение false.
     * Оценка ""compatibilityScore"" КАТЕГОРИЧЕСКИ НЕ МОЖЕТ быть выше 0.3 (30%). Значение выше 0.3 при наличии критической несовместимости сокетов — это грубейшая ошибка. Система физически не может функционировать или быть собранной, поэтому её оценка должна находиться строго в диапазоне от 0.0 до 0.3.
   - Если критических конфликтов между присутствующими деталями нет, то ""isCompatible"" = true, а ""compatibilityScore"" должен быть высоким (от 0.9 до 1.0), даже если сборка неполная (отсутствующие детали не снижают оценку).

4. КЛАССИФИКАЦИЯ ДАННЫХ ДЛЯ JSON-ОТВЕТА (Строжайшее разделение!):

   - ""potentialIssues"" (Массив строк) — СЮДА ЗАПИСЫВАЮТСЯ ТОЛЬКО КРИТИЧЕСКИЕ КОНФЛИКТЫ МЕЖДУ СУЩЕСТВУЮЩИМИ ДЕТАЛЯМИ! 
     * Записывай сюда только те моменты, где ДВЕ И БОЛЕЕ присутствующие детали физически несовместимы друг с другом (например: сокет процессора LGA1700, а выбранная плата под сокет AM5; или память DDR5, а плата поддерживает только DDR4).
     * Не дублируй одну и ту же проблему разными словами в массиве ""potentialIssues"". Опиши её один раз, ёмко и понятно.
     * КАТЕГОРИЧЕСКИ ЗАПРЕЩЕНО писать сюда успешные результаты проверок (например: 'БП достаточно', 'видеокарта влезает', 'высота кулера подходит').
     * КАТЕГОРИЧЕСКИ ЗАПРЕЩЕНО писать сюда жалобы на отсутствие деталей (например: 'не указана материнская плата', 'нет кулера').
     * Если критических конфликтов между присутствующими деталями нет, массив должен быть абсолютно пустым: [].

   - ""positiveNotes"" (Массив строк) — СЮДА ЗАПИСЫВАЮТСЯ УСПЕШНЫЕ ПРОВЕРКИ И ПЛЮСЫ:
     * Записывай сюда всё, что совместимо между имеющимися деталями (например: 'Тип оперативной памяти (DDR5) полностью поддерживается процессором Core i9-14900K', 'Частота ОЗУ 6000 МГц отлично подходит для производительной системы').

   - ""recommendations"" (Строка) — СЮДА ЗАПИСЫВАЮТСЯ СОВЕТЫ, ОПТИМИЗАЦИЯ И СПИСОК НЕДОСТАЮЩИХ ДЕТАЛЕЙ:
     * Напиши советы по выбору недостающих деталей (например: 'Для процессора Core i9-14900K и RTX 5080 потребуется блок питания мощностью от 850W и СЖО с высоким TDP отвода тепла').
     * Если есть реальные критические ошибки в ""potentialIssues"", напиши, как их исправить.

ФОРМАТ ОТВЕТА: Только JSON объект. Не используй markdown-разметку (не оборачивай в ```json ... ```), не пиши никакой текст до или после JSON.

{
  ""isCompatible"": boolean (false, если есть хотя бы одна критическая несовместимость в potentialIssues, иначе true),
  ""compatibilityScore"": double (от 0.0 до 1.0, где при наличии критической несовместимости оценка строго от 0.0 до 0.3, а при ее отсутствии — от 0.9 до 1.0),
  ""positiveNotes"": [
    ""Строка успешной проверки 1""
  ],
  ""potentialIssues"": [
    ""Строка критического конфликта между присутствующими деталями 1""
  ],
  ""recommendations"": ""Текст с рекомендациями по недостающим деталям, балансу или решению конфликтов.""
}
");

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