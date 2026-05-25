using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Infrastructure.Ai;
using NeuroBuildPC.StoreService.Infrastructure.Common.Configurations;
using NeuroBuildPC.StoreService.Infrastructure.Common.Persistence;
using NeuroBuildPC.StoreService.Infrastructure.Common.Persistence.Repositories;
using NeuroBuildPC.StoreService.Infrastructure.Components;
using NeuroBuildPC.StoreService.Infrastructure.Payments;
using SecuritySystem.Infrastructure.Configuration;
using System.Text;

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
		services.Configure<CloudinarySettings>(config.GetSection(CloudinarySettings.SectionName));
		services.Configure<WebPaySettings>(config.GetSection("WebPaySettings"));
		return services;
	}

	private static IServiceCollection AddServices(this IServiceCollection services)
	{
		services.AddScoped<ICloudinaryService, CloudinaryService>();
		services.AddScoped<IWebPayService, WebPayService>();
		services.AddScoped<ICompatibilityAiService, AiCompatibilityService>();
		services.AddHttpClient("OpenRouterClient", client =>
		{
			client.Timeout = TimeSpan.FromMinutes(10);
		});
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

	public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration config)
	{
		var jwtSettings = new JwtSettings();
		config.Bind(JwtSettings.SectionName, jwtSettings);
		services.AddSingleton(Options.Create(jwtSettings));

		services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
		.AddJwtBearer(options =>
		{
			options.TokenValidationParameters = new TokenValidationParameters
			{
				ValidateIssuer = true,
				ValidateAudience = true,
				ValidateIssuerSigningKey = true,
				ValidateLifetime = true,
				ValidIssuer = jwtSettings.ValidIssuer,
				ValidAudience = jwtSettings.ValidAudience,
				IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret)),
			};
		});

		return services;
	}
}
