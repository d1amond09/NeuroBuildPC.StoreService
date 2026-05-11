using NeuroBuildPC.StoreService.Api;
using NeuroBuildPC.StoreService.Application;
using NeuroBuildPC.StoreService.Infrastructure;
using NeuroBuildPC.StoreService.Infrastructure.Common.Configurations;

var builder = WebApplication.CreateBuilder(args);
builder.Services.Configure<LlmSettings>(builder.Configuration.GetSection("LlmSettings"));

builder.Services
	.AddInfrastructure(builder.Configuration)
	.AddApplication()
	.AddPresentation(builder.Environment);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI(c =>
	{
		c.SwaggerEndpoint("/swagger/v1/swagger.json", "NeuroBuildPC API v1");
		c.RoutePrefix = string.Empty;
	});
}

app.UseCors();
app.UseHttpsRedirection();
app.MapControllers();
app.Run();
