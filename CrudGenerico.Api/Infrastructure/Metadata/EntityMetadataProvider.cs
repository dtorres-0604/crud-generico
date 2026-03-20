using CrudGenerico.Api.Application.Dtos;
using CrudGenerico.Api.Domain.Entities;

namespace CrudGenerico.Api.Infrastructure.Metadata;

public class EntityMetadataProvider : IEntityMetadataProvider
{
    private static readonly IReadOnlyDictionary<string, EntityMetadata> Metadata =
        new Dictionary<string, EntityMetadata>(StringComparer.OrdinalIgnoreCase)
        {
            ["sucursal"] = new(
                "sucursal",
                typeof(Sucursal),
                typeof(SucursalDto),
                typeof(SucursalCreateDto),
                typeof(SucursalUpdateDto),
                typeof(int)),
            ["supervisor"] = new(
                "supervisor",
                typeof(Supervisor),
                typeof(SupervisorDto),
                typeof(SupervisorCreateDto),
                typeof(SupervisorUpdateDto),
                typeof(int)),
            ["producto"] = new(
                "producto",
                typeof(Producto),
                typeof(ProductoDto),
                typeof(ProductoCreateDto),
                typeof(ProductoUpdateDto),
                typeof(int)),
            ["categoria"] = new(
                "categoria",
                typeof(Categoria),
                typeof(CategoriaDto),
                typeof(CategoriaCreateDto),
                typeof(CategoriaUpdateDto),
                typeof(int)),
            ["proveedor"] = new(
                "proveedor",
                typeof(Proveedor),
                typeof(ProveedorDto),
                typeof(ProveedorCreateDto),
                typeof(ProveedorUpdateDto),
                typeof(int)),
        };

    public EntityMetadata? GetByName(string entityName)
    {
        return Metadata.TryGetValue(entityName, out var metadata) ? metadata : null;
    }

    public IReadOnlyCollection<EntityMetadata> GetAll()
    {
        return Metadata.Values.ToArray();
    }
}
