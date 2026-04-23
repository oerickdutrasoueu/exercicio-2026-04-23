using System.Text.Json;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace CashFlow.Infrastructure.Swagger;

/// <summary>
/// Provides default values for Swagger operations.
/// </summary>
/// <remarks>
/// This filter enriches Swagger operations by applying default values, removing
/// unsupported response content, and marking deprecated endpoints.
/// </remarks>
public class SwaggerDefaultValues : IOperationFilter
{
    /// <summary>
    /// Applies default values to the Swagger operation.
    /// </summary>
    /// <remarks>
    /// This method updates operation metadata with parameter descriptions and
    /// example values based on API descriptions.
    /// </remarks>
    /// <param name="operation">The Swagger operation to update.</param>
    /// <param name="context">The operation filter context.</param>
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var apiDescription = context.ApiDescription;

        operation.Deprecated |= apiDescription.IsDeprecated();

        foreach (var responseType in context.ApiDescription.SupportedResponseTypes)
        {
            var responseKey = responseType.IsDefaultResponse
                ? "default"
                : responseType.StatusCode.ToString();

            if (
                operation.Responses != null
                && operation.Responses.TryGetValue(responseKey, out var response)
                && response?.Content != null
            )
            {
                var keysToRemove = response
                    .Content.Keys.Where(contentType =>
                        !responseType.ApiResponseFormats.Any(x => x.MediaType == contentType)
                    )
                    .ToList();

                foreach (var contentType in keysToRemove)
                {
                    response.Content.Remove(contentType);
                }
            }
        }

        if (operation.Parameters == null)
        {
            return;
        }

        foreach (var parameter in operation.Parameters)
        {
            var description = apiDescription.ParameterDescriptions.First(p =>
                p.Name == parameter.Name
            );

            parameter.Description ??= description.ModelMetadata?.Description;

            if (
                parameter.Schema != null
                && description.DefaultValue != null
                && description.ModelMetadata != null
            )
            {
                var json = JsonSerializer.Serialize(
                    description.DefaultValue,
                    description.ModelMetadata.ModelType
                );
                if (parameter.Extensions != null && !parameter.Extensions.ContainsKey("x-example"))
                {
                    parameter.Extensions["x-example"] = new OpenApiString(json);
                }
            }

            if (description.IsRequired)
            {
                if (parameter.Extensions != null && !parameter.Extensions.ContainsKey("x-required"))
                {
                    parameter.Extensions["x-required"] = new OpenApiBoolean(true);
                }
            }
        }
    }
}
