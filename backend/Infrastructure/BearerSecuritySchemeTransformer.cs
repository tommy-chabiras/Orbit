using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace backend.Infrastructure
{
	public sealed class BearerSecuritySchemeTransformer : IOpenApiDocumentTransformer
	{
		public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
		{
			document.Components ??= new OpenApiComponents();
			document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();

			document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
			{
				Type = SecuritySchemeType.Http,
				Scheme = "bearer",
				BearerFormat = "JWT",
				In = ParameterLocation.Header,
				Name = "Authorization"
			};

			document.Security ??= new List<OpenApiSecurityRequirement>();
			document.Security.Add(new OpenApiSecurityRequirement
			{
				[new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
			});

			return Task.CompletedTask;
		}
	}
}