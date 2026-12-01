using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ClinicManagement.Api.Swagger;

// One Swagger document per API version (v1, v2), built from what Asp.Versioning discovered.
public class ConfigureSwaggerOptions(IApiVersionDescriptionProvider provider) : IConfigureOptions<SwaggerGenOptions>
{
    public void Configure(SwaggerGenOptions options)
    {
        foreach (var d in provider.ApiVersionDescriptions)
            options.SwaggerDoc(d.GroupName, new OpenApiInfo
            {
                Title = "Clinic API",
                Version = d.ApiVersion.ToString(),
                Description = d.IsDeprecated ? "Deprecated: some endpoints have a newer version." : null
            });
    }
}
