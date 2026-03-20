using CrudGenerico.Api.Application.Dtos;
using CrudGenerico.Api.Application.Mapping;
using CrudGenerico.Api.Domain.Entities;

namespace CrudGenerico.Tests;

public class ReflectionObjectMapperTests
{
    private readonly ReflectionObjectMapper _mapper = new();

    [Fact]
    public void Map_Should_CopyMatchingProperties()
    {
        var dto = new ProductoCreateDto
        {
            Nombre = "Paracetamol",
            CategoriaId = 1,
            Precio = 89.50m,
            Activo = true,
        };

        var entity = _mapper.Map<Producto>(dto);

        Assert.Equal("Paracetamol", entity.Nombre);
        Assert.Equal(1, entity.CategoriaId);
        Assert.Equal(89.50m, entity.Precio);
        Assert.True(entity.Activo);
    }

    [Fact]
    public void ApplyNonNull_Should_NotOverrideWithNullValues()
    {
        var existing = new Producto
        {
            Id = 10,
            Nombre = "Producto Original",
            CategoriaId = 1,
            Precio = 50m,
            Activo = true,
            FechaCreacion = DateTime.UtcNow.AddDays(-1),
            FechaModificacion = DateTime.UtcNow.AddDays(-1),
        };

        var updateDto = new ProductoUpdateDto
        {
            Nombre = null,
            Precio = 75m,
            CategoriaId = null,
            Activo = null,
        };

        _mapper.ApplyNonNull(updateDto, existing);

        Assert.Equal("Producto Original", existing.Nombre);
        Assert.Equal(1, existing.CategoriaId);
        Assert.Equal(75m, existing.Precio);
        Assert.True(existing.Activo);
    }
}
