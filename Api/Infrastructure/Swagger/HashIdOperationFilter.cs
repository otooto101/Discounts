using Api.Attributes;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Linq;

namespace Api.Infrastructure.Swagger
{
    public class HashIdOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var hashIdParameters = context.ApiDescription.ParameterDescriptions
                .Where(x => x.CustomAttributes().Any(a => a is FromHashIdAttribute));

            foreach (var parameter in hashIdParameters)
            {
                var openApiParameter = operation.Parameters
                    .FirstOrDefault(p => p.Name.Equals(parameter.Name, StringComparison.OrdinalIgnoreCase));

                if (openApiParameter != null)
                {
                    openApiParameter.Schema.Type = "string";
                    openApiParameter.Schema.Format = null;

                    // THE FIX: Check the actual Route URL (e.g., "api/v1/offers/{id}") 
                    // instead of trusting ASP.NET Core's default source mapping.
                    var isRouteParam = context.ApiDescription.RelativePath?.Contains($"{{{parameter.Name}}}") == true;

                    if (isRouteParam)
                    {
                        openApiParameter.In = ParameterLocation.Path;
                        openApiParameter.Required = true;
                    }
                }
            }
        }
    }
}