using Microsoft.OpenApi;
using System.Text.Json.Serialization;

namespace NeuroBuildPC.StoreService.Api;

public static class DependencyInjection
{
	public static IServiceCollection AddPresentation(
		this IServiceCollection services,
		IWebHostEnvironment environment)
	{
		services.AddSwagger();
		services.AddCors(options =>
		{
			options.AddDefaultPolicy(builder =>
				builder.AllowAnyOrigin()
					.AllowAnyHeader()
					.AllowAnyMethod()
					.WithExposedHeaders("X-Pagination"));
		});

		services.AddControllers()
			.AddJsonOptions(opts =>
				opts.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

		services.AddEndpointsApiExplorer();

		return services;
	}

	public static IServiceCollection AddSwagger(this IServiceCollection services)
	{
		services.AddSwaggerGen(s =>
		{
			s.SwaggerDoc("v1", new OpenApiInfo
			{
				Title = "NeuroBuildPC StoreService API",
				Version = "v1"
			});
			s.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
		});

		return services;
	}

}
