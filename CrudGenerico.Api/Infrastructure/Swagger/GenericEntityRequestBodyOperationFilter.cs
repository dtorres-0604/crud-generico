using CrudGenerico.Api.Infrastructure.Metadata;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace CrudGenerico.Api.Infrastructure.Swagger;

public class GenericEntityRequestBodyOperationFilter(IEntityMetadataProvider metadataProvider) : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var relativePath = context.ApiDescription.RelativePath;
        if (relativePath is null || !relativePath.StartsWith("api/entity/{entityName}", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var httpMethod = context.ApiDescription.HttpMethod;
        if (httpMethod is null)
        {
            return;
        }

        if (!httpMethod.Equals("POST", StringComparison.OrdinalIgnoreCase)
            && !httpMethod.Equals("PUT", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        if (operation.RequestBody is null)
        {
            return;
        }

        var dtoTypes = metadataProvider.GetAll()
            .Select(metadata =>
                httpMethod.Equals("POST", StringComparison.OrdinalIgnoreCase)
                    ? metadata.CreateDtoType
                    : metadata.UpdateDtoType ?? metadata.CreateDtoType)
            .Distinct()
            .ToList();

        if (dtoTypes.Count == 0)
        {
            return;
        }

        var schema = new OpenApiSchema
        {
            OneOf = dtoTypes
                .Select(dtoType => context.SchemaGenerator.GenerateSchema(dtoType, context.SchemaRepository))
                .ToList(),
            Description = "Body dinamico segun entityName."
        };

        operation.RequestBody.Content["application/json"] = new OpenApiMediaType
        {
            Schema = schema
        };
    }
}
