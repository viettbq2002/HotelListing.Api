using HotelListing.Api.Common.Constants;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace HotelListing.Api.Filters;

public class SecurityRequirementsOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var endpointAttributes = context.MethodInfo.DeclaringType?
            .GetCustomAttributes(true)
            .Union(context.MethodInfo.GetCustomAttributes(true))
            .ToArray() ?? [];

        if (endpointAttributes.OfType<AllowAnonymousAttribute>().Any())
        {
            return;
        }

        var authAttributes = endpointAttributes.OfType<AuthorizeAttribute>().ToArray();
        if (authAttributes.Length > 0)
        {
            var responses = operation.Responses ??= new OpenApiResponses();
            responses.TryAdd("401", new OpenApiResponse { Description = "Unauthorized" });
            responses.TryAdd("403", new OpenApiResponse { Description = "Forbidden" });

            var schemes = authAttributes
                .SelectMany(attribute => (attribute.AuthenticationSchemes ?? string.Empty)
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            if (schemes.Length == 0)
            {
                schemes = [JwtBearerDefaults.AuthenticationScheme];
            }

            var securityRequirements = new List<OpenApiSecurityRequirement>();
            foreach (var scheme in schemes)
            {
                var securitySchemeId = scheme switch
                {
                    AuthenticationDefaults.ApiKeyScheme => "ApiKey",
                    JwtBearerDefaults.AuthenticationScheme => "Bearer",
                    _ => null
                };

                if (securitySchemeId is not null)
                {
                    securityRequirements.Add(new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecuritySchemeReference(securitySchemeId, context.Document, null)] = []
                    });
                }
            }

            if (securityRequirements.Any())
            {
                operation.Security = securityRequirements;
            }
        }
    }
}