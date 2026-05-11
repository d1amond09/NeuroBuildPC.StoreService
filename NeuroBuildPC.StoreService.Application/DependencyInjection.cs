using Microsoft.Extensions.DependencyInjection;
using NeuroBuildPC.StoreService.Application.Common.Mappings;
using System.Reflection;

namespace NeuroBuildPC.StoreService.Application;

public static class DependencyInjection
{
	public static IServiceCollection AddApplication(this IServiceCollection services)
	{
		services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

		services.AddAutoMapper(x =>
		{
			x.AddProfile(new MappingProfile());
			x.AddProfile(new ComponentWriteMappingProfile());
		});

		return services;
	}
}

