using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Application.UseCases.AiConfig.Commands.UpdateAiConfig;
using NeuroBuildPC.StoreService.Application.UseCases.AiConfig.Queries.GetAiConfig;
using NeuroBuildPC.StoreService.Domain.Aggregates;

namespace NeuroBuildPC.StoreService.Application.UseCases.AiConfig;

public class SettingsHandlers(IRepositoryManager repository) :
	IRequestHandler<GetAiConfigQuery, AiConfiguration?>,
	IRequestHandler<UpdateAiConfigCommand, AiConfiguration>
{
	public async Task<AiConfiguration?> Handle(GetAiConfigQuery request, CancellationToken ct) =>
		await repository.AiConfiguration.GetConfigurationAsync(false);

	public async Task<AiConfiguration> Handle(UpdateAiConfigCommand request, CancellationToken ct)
	{
		var config = await repository.AiConfiguration.GetConfigurationAsync(true);
		if (config == null)
		{
			config = new AiConfiguration(request.ModelName, request.ApiKey);
			repository.AiConfiguration.CreateConfiguration(config);
		}
		else
		{
			config.Update(request.ModelName, request.ApiKey);
		}
		await repository.SaveAsync();
		return config;
	}
}
