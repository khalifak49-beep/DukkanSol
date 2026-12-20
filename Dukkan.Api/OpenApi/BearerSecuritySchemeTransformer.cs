using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi.Models;

namespace Dukkan.Api.OpenApi
{
    // Tells the OpenAPI document (and so the Scalar page) that the API uses "Authorization: Bearer <token>"
    internal sealed class BearerSecuritySchemeTransformer : IOpenApiDocumentTransformer
    {
        public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
        {
            var scheme = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Paste the token from POST /api/auth/login"
            };

            document.Components ??= new OpenApiComponents();
            document.Components.SecuritySchemes["Bearer"] = scheme;

            // Send the token with every request (endpoints that don't need it simply ignore it)
            document.SecurityRequirements.Add(new OpenApiSecurityRequirement
            {
                [new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                }] = Array.Empty<string>()
            });

            return Task.CompletedTask;
        }
    }
}
