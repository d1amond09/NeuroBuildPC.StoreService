using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Infrastructure.Ai;
using NeuroBuildPC.StoreService.Infrastructure.Common.Configurations;
using NeuroBuildPC.StoreService.Infrastructure.Common.Persistence;
using NeuroBuildPC.StoreService.Infrastructure.Common.Persistence.Repositories;

namespace NeuroBuildPC.StoreService.Infrastructure;

public static class DependencyInjection
{
	public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
	{
		services
			.AddConfigurations(config)
			.AddServices()
			.AddPersistence(config);

		return services;
	}

	private static IServiceCollection AddConfigurations(this IServiceCollection services, IConfiguration config)
	{
		return services;
	}

	private static IServiceCollection AddServices(this IServiceCollection services)
	{
		services.AddScoped<ICompatibilityAiService, GeminiCompatibilityService>();
		return services;
	}

	private static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
	{
		string connectionString = configuration.GetConnectionString("Default") ?? string.Empty;

		services.AddDbContext<AppDbContext>(opts =>
			opts.UseNpgsql(connectionString, b =>
			{
				b.MigrationsAssembly("NeuroBuildPC.StoreService.Infrastructure");
				b.EnableRetryOnFailure();
			})
		);

		services.AddScoped<IRepositoryManager, RepositoryManager>();

		return services;
	}
}
