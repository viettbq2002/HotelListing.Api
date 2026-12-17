using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace HotelListing.Api.Filters;

public class SecurityRequirementsOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var authAttributes = context.MethodInfo.DeclaringType?
            .GetCustomAttributes(true)
            .Union(context.MethodInfo.GetCustomAttributes(true))
            .OfType<AuthorizeAttribute>();

        if (authAttributes?.Any() == true)
        {
            var responses = operation.Responses ??= new OpenApiResponses();
            responses.TryAdd("401", new OpenApiResponse { Description = "Unauthorized" });
            responses.TryAdd("403", new OpenApiResponse { Description = "Forbidden" });

            var securityRequirements = new List<OpenApiSecurityRequirement>();

            // Check for API Key authentication
            if (context.MethodInfo.DeclaringType?.GetCustomAttributes(true)
                .Any(attr => attr.GetType().Name.Contains("ApiKey")) == true)
            {
                securityRequirements.Add(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecuritySchemeReference("ApiKey", null, null),
                        []
                    }
                });
            }

            // Check for Basic authentication
            if (context.MethodInfo.DeclaringType?.GetCustomAttributes(true)
                .Any(attr => attr.GetType().Name.Contains("Basic")) == true)
            {
                securityRequirements.Add(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecuritySchemeReference("Basic", null, null),
                        []
                    }
                });
            }

            if (securityRequirements.Any())
            {
                operation.Security = securityRequirements;
            }
        }
    }
}