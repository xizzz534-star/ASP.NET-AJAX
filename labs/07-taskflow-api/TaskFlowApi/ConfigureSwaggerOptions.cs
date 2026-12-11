using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace TaskFlowApi;

/// <summary>Создаёт отдельный Swagger-документ для каждой версии API.</summary>
public class ConfigureSwaggerOptions(IApiVersionDescriptionProvider provider) : IConfigureOptions<SwaggerGenOptions>
{
    public void Configure(SwaggerGenOptions options)
    {
        foreach (var d in provider.ApiVersionDescriptions)
        {
            options.SwaggerDoc(d.GroupName, new OpenApiInfo
            {
                Title = "TaskFlow API",
                Version = d.ApiVersion.ToString(),
                Description = d.IsDeprecated ? "⚠ Эта версия API устарела (deprecated)." : "REST API для управления задачами."
            });
        }
    }
}
