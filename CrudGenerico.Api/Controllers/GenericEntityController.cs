using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Text.Json;
using CrudGenerico.Api.Application.Services;
using CrudGenerico.Api.Infrastructure.Metadata;
using Microsoft.AspNetCore.Mvc;

namespace CrudGenerico.Api.Controllers;

[ApiController]
[Route("api/entity/{entityName}")]
public class GenericEntityController(
    IGenericCrudService genericCrudService,
    IEntityMetadataProvider metadataProvider,
    ILogger<GenericEntityController> logger) : ControllerBase
{
    private const string InternalErrorMessage = "Ocurrio un error interno.";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    [HttpGet("dto")]
    public IActionResult GetDtoTemplate(string entityName, [FromQuery] string operation = "create")
    {
        var metadata = metadataProvider.GetByName(entityName);
        if (metadata is null)
        {
            return NotFound(new { message = $"La entidad '{entityName}' no esta registrada." });
        }

        var dtoType = ResolveDtoType(metadata, operation, out var normalizedOperation);
        if (dtoType is null)
        {
            return BadRequest(new
            {
                message = "Operacion no valida. Use create, update o read.",
                operation,
            });
        }

        var properties = BuildDtoProperties(dtoType);
        var example = BuildDtoExample(dtoType);
        var response = new Dictionary<string, object?>
        {
            ["entityName"] = metadata.EntityName,
            ["operation"] = normalizedOperation,
            ["dto"] = new
            {
                dtoType = dtoType.Name,
                properties,
                example,
            },
        };

        if (normalizedOperation == "create")
        {
            response["postExample"] = BuildHttpExample(metadata.EntityName, "create", metadata.CreateDtoType);
        }
        else if (normalizedOperation == "update")
        {
            var putType = metadata.UpdateDtoType ?? metadata.CreateDtoType;
            response["putExample"] = BuildHttpExample(metadata.EntityName, "update", putType);
        }
        else if (normalizedOperation == "read")
        {
            response["getExample"] = new
            {
                method = "GET",
                listUrl = $"/api/entity/{metadata.EntityName}",
                byIdUrl = $"/api/entity/{metadata.EntityName}/{{id}}",
            };
        }

        return Ok(response);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(string entityName)
    {
        var metadata = metadataProvider.GetByName(entityName);
        if (metadata is null)
        {
            return NotFound(new { message = $"La entidad '{entityName}' no esta registrada." });
        }

        try
        {
            var result = await InvokeGenericServiceAsync(
                nameof(IGenericCrudService.GetAllAsync),
                [metadata.ReadDtoType, metadata.EntityType],
                []);

            return ToActionResult(result, data => Ok(data));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al obtener listado de {EntityName}.", entityName);
            return StatusCode(500, new { message = InternalErrorMessage });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string entityName, string id)
    {
        var metadata = metadataProvider.GetByName(entityName);
        if (metadata is null)
        {
            return NotFound(new { message = $"La entidad '{entityName}' no esta registrada." });
        }

        if (!TryConvertId(id, metadata.KeyType, out var typedId))
        {
            return BadRequest(new { message = "El id enviado no tiene el formato esperado." });
        }

        try
        {
            var result = await InvokeGenericServiceAsync(
                nameof(IGenericCrudService.GetByIdAsync),
                [metadata.ReadDtoType, metadata.EntityType],
                [typedId]);

            return ToActionResult(result, data => Ok(data));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al obtener por id en {EntityName}.", entityName);
            return StatusCode(500, new { message = InternalErrorMessage });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create(string entityName, [FromBody] JsonElement payload)
    {
        var metadata = metadataProvider.GetByName(entityName);
        if (metadata is null)
        {
            return NotFound(new { message = $"La entidad '{entityName}' no esta registrada." });
        }

        if (!TryDeserialize(payload, metadata.CreateDtoType, out var dto, out var errors))
        {
            return BadRequest(new { message = "Body invalido.", errors });
        }

        try
        {
            var result = await InvokeGenericServiceAsync(
                nameof(IGenericCrudService.AddAsync),
                [metadata.CreateDtoType, metadata.ReadDtoType, metadata.EntityType],
                [dto!]);

            return ToActionResult(result, data =>
            {
                var createdId = data is null ? null : GetEntityId(data);
                return Created($"/api/entity/{entityName}/{createdId}", data);
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al crear registro en {EntityName}.", entityName);
            return StatusCode(500, new { message = InternalErrorMessage });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string entityName, string id, [FromBody] JsonElement payload)
    {
        var metadata = metadataProvider.GetByName(entityName);
        if (metadata is null)
        {
            return NotFound(new { message = $"La entidad '{entityName}' no esta registrada." });
        }

        if (!TryConvertId(id, metadata.KeyType, out var typedId))
        {
            return BadRequest(new { message = "El id enviado no tiene el formato esperado." });
        }

        var updateType = metadata.UpdateDtoType ?? metadata.CreateDtoType;
        if (!TryDeserialize(payload, updateType, out var dto, out var errors))
        {
            return BadRequest(new { message = "Body invalido.", errors });
        }

        try
        {
            var result = await InvokeGenericServiceAsync(
                nameof(IGenericCrudService.UpdateAsync),
                [updateType, metadata.EntityType],
                [typedId, dto!]);

            return ToActionResult(result, _ => Ok(new { message = "Registro actualizado." }));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al actualizar registro en {EntityName}.", entityName);
            return StatusCode(500, new { message = InternalErrorMessage });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(
        string entityName,
        string id,
        [FromHeader(Name = "If-Match")] string? ifMatch)
    {
        var metadata = metadataProvider.GetByName(entityName);
        if (metadata is null)
        {
            return NotFound(new { message = $"La entidad '{entityName}' no esta registrada." });
        }

        if (!TryConvertId(id, metadata.KeyType, out var typedId))
        {
            return BadRequest(new { message = "El id enviado no tiene el formato esperado." });
        }

        try
        {
            var rowVersion = TryParseRowVersion(ifMatch);
            var result = await InvokeGenericServiceAsync(
                nameof(IGenericCrudService.DeleteAsync),
                [metadata.EntityType],
                [typedId, rowVersion]);

            return ToActionResult(result, _ => Ok(new { message = "Registro desactivado." }));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al eliminar registro en {EntityName}.", entityName);
            return StatusCode(500, new { message = InternalErrorMessage });
        }
    }

    private async Task<object?> InvokeGenericServiceAsync(string methodName, Type[] genericTypes, object?[] args)
    {
        var method = typeof(IGenericCrudService)
            .GetMethods()
            .Single(m => m.Name == methodName && m.GetGenericArguments().Length == genericTypes.Length);

        var concreteMethod = method.MakeGenericMethod(genericTypes);
        var task = (Task?)concreteMethod.Invoke(genericCrudService, args)
            ?? throw new InvalidOperationException("No se pudo ejecutar el metodo generico.");

        await task;

        var resultProperty = task.GetType().GetProperty("Result", BindingFlags.Public | BindingFlags.Instance);
        return resultProperty?.GetValue(task);
    }

    private static bool TryConvertId(string rawId, Type keyType, out object typedId)
    {
        typedId = rawId;

        if (keyType == typeof(string))
        {
            return true;
        }

        if (keyType == typeof(Guid))
        {
            var ok = Guid.TryParse(rawId, out var guidValue);
            typedId = guidValue;
            return ok;
        }

        if (keyType == typeof(int))
        {
            var ok = int.TryParse(rawId, out var intValue);
            typedId = intValue;
            return ok;
        }

        if (keyType == typeof(long))
        {
            var ok = long.TryParse(rawId, out var longValue);
            typedId = longValue;
            return ok;
        }

        try
        {
            typedId = Convert.ChangeType(rawId, keyType);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private IActionResult ToActionResult(object? resultObject, Func<object?, IActionResult> onSuccess)
    {
        if (resultObject is null)
        {
            return StatusCode(500, new { message = InternalErrorMessage });
        }

        var successValue = resultObject.GetType().GetProperty("Succeeded")?.GetValue(resultObject);
        var succeeded = successValue is bool b && b;
        var message = resultObject.GetType().GetProperty("Message")?.GetValue(resultObject) as string;
        var errorCode = resultObject.GetType().GetProperty("ErrorCode")?.GetValue(resultObject) as string;

        if (succeeded)
        {
            var data = resultObject.GetType().GetProperty("Data")?.GetValue(resultObject);
            return onSuccess(data);
        }

        return errorCode switch
        {
            "NOT_FOUND" => NotFound(new { message = message ?? "Registro no encontrado." }),
            "CONCURRENCY_CONFLICT" => Conflict(new { message = message ?? "Conflicto de concurrencia." }),
            _ => BadRequest(new { message = message ?? "No se pudo completar la operacion." }),
        };
    }

    private static byte[]? TryParseRowVersion(string? rawEtag)
    {
        if (string.IsNullOrWhiteSpace(rawEtag))
        {
            return null;
        }

        var normalized = rawEtag.Trim();
        if (normalized.StartsWith("W/", StringComparison.OrdinalIgnoreCase))
        {
            normalized = normalized[2..];
        }

        normalized = normalized.Trim('"');

        try
        {
            return Convert.FromBase64String(normalized);
        }
        catch
        {
            return null;
        }
    }

    private static bool TryDeserialize(JsonElement payload, Type dtoType, out object? dto, out List<string> validationErrors)
    {
        dto = null;
        validationErrors = [];

        try
        {
            dto = JsonSerializer.Deserialize(payload.GetRawText(), dtoType, JsonOptions);
            if (dto is null)
            {
                validationErrors.Add("No fue posible deserializar el body.");
                return false;
            }

            var context = new ValidationContext(dto);
            var results = new List<ValidationResult>();
            if (!Validator.TryValidateObject(dto, context, results, validateAllProperties: true))
            {
                validationErrors.AddRange(results.Select(r => r.ErrorMessage ?? "Error de validacion."));
                return false;
            }

            return true;
        }
        catch (JsonException ex)
        {
            validationErrors.Add(ex.Message);
            return false;
        }
    }

    private static object? GetEntityId(object entity)
    {
        var idProperty = entity.GetType().GetProperty("Id", BindingFlags.Public | BindingFlags.Instance);
        return idProperty?.GetValue(entity);
    }

    private static Type? ResolveDtoType(EntityMetadata metadata, string operation, out string normalizedOperation)
    {
        normalizedOperation = operation.Trim().ToLowerInvariant();

        return normalizedOperation switch
        {
            "create" => metadata.CreateDtoType,
            "update" => metadata.UpdateDtoType ?? metadata.CreateDtoType,
            "read" => metadata.ReadDtoType,
            _ => null,
        };
    }

    private static IEnumerable<object> BuildDtoProperties(Type dtoType)
    {
        var properties = dtoType
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanWrite || p.CanRead)
            .Select(property => new
            {
                name = property.Name,
                type = GetFriendlyTypeName(property.PropertyType),
                required = property.GetCustomAttribute<RequiredAttribute>() is not null,
                nullable = IsNullable(property.PropertyType),
                validations = property
                    .GetCustomAttributes()
                    .OfType<ValidationAttribute>()
                    .Select(v => v.GetType().Name.Replace("Attribute", string.Empty))
                    .ToArray(),
                example = GetExampleValue(property.PropertyType),
            });

        return properties;
    }

    private static object BuildDtoExample(Type dtoType)
    {
        var properties = dtoType
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanWrite)
            .ToDictionary(
                p => char.ToLowerInvariant(p.Name[0]) + p.Name[1..],
                p => GetExampleValue(p.PropertyType));

        return properties;
    }

    private static object BuildHttpExample(string entityName, string operation, Type dtoType)
    {
        var op = operation.Trim().ToLowerInvariant();

        if (op == "create")
        {
            return new
            {
                method = "POST",
                url = $"/api/entity/{entityName}",
                headers = new
                {
                    ContentType = "application/json",
                },
                body = BuildDtoExample(dtoType),
            };
        }

        return new
        {
            method = "PUT",
            url = $"/api/entity/{entityName}/{{id}}",
            headers = new
            {
                ContentType = "application/json",
                IfMatch = "\"base64-rowversion\"",
            },
            body = BuildDtoExample(dtoType),
        };
    }

    private static string GetFriendlyTypeName(Type type)
    {
        var nonNullable = Nullable.GetUnderlyingType(type) ?? type;

        if (nonNullable == typeof(string)) return "string";
        if (nonNullable == typeof(int)) return "int";
        if (nonNullable == typeof(long)) return "long";
        if (nonNullable == typeof(decimal)) return "decimal";
        if (nonNullable == typeof(bool)) return "bool";
        if (nonNullable == typeof(DateTime)) return "DateTime";
        if (nonNullable == typeof(byte[])) return "byte[]";
        if (nonNullable == typeof(Guid)) return "Guid";

        return nonNullable.Name;
    }

    private static bool IsNullable(Type type)
    {
        return !type.IsValueType || Nullable.GetUnderlyingType(type) is not null;
    }

    private static object? GetExampleValue(Type type)
    {
        var nonNullable = Nullable.GetUnderlyingType(type) ?? type;

        if (nonNullable == typeof(string)) return "string";
        if (nonNullable == typeof(int)) return 1;
        if (nonNullable == typeof(long)) return 1L;
        if (nonNullable == typeof(decimal)) return 99.99m;
        if (nonNullable == typeof(bool)) return true;
        if (nonNullable == typeof(DateTime)) return DateTime.UtcNow;
        if (nonNullable == typeof(Guid)) return Guid.Empty;
        if (nonNullable == typeof(byte[])) return "base64-rowversion";

        return null;
    }
}
