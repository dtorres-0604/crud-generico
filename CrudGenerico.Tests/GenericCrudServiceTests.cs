using CrudGenerico.Api.Application.Dtos;
using CrudGenerico.Api.Application.Mapping;
using CrudGenerico.Api.Application.Services;
using CrudGenerico.Api.Domain.Entities;
using CrudGenerico.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CrudGenerico.Tests;

public class GenericCrudServiceTests
{
    private static AppDbContext BuildContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task AddAsync_Should_InsertRecordAndSetAuditFields()
    {
        await using var context = BuildContext();
        var service = new GenericCrudService(context, new ReflectionObjectMapper());

        var dto = new CategoriaCreateDto
        {
            Descripcion = "Cuidado Personal",
            Codigo = "CP-001",
            Activo = true,
        };

        var createdResult = await service.AddAsync<CategoriaCreateDto, CategoriaDto, Categoria>(dto);
        var created = createdResult.Data;

        Assert.True(createdResult.Succeeded);
        Assert.NotNull(created);
        Assert.True(created.Id > 0);
        Assert.Equal("Cuidado Personal", created.Descripcion);
        Assert.NotEqual(default, created.FechaCreacion);
        Assert.NotEqual(default, created.FechaModificacion);

        var fromDb = await context.Categorias.FindAsync(created.Id);
        Assert.NotNull(fromDb);
    }

    [Fact]
    public async Task UpdateAsync_Should_ApplyPartialChanges()
    {
        await using var context = BuildContext();
        var mapper = new ReflectionObjectMapper();
        var service = new GenericCrudService(context, mapper);

        var createdResult = await service.AddAsync<ProductoCreateDto, ProductoDto, Producto>(new ProductoCreateDto
        {
            Nombre = "Producto A",
            CategoriaId = 1,
            Precio = 100m,
            Activo = true,
        });

        var created = createdResult.Data!;

        var originalFechaCreacion = created.FechaCreacion;

        var updateResult = await service.UpdateAsync<ProductoUpdateDto, Producto>(created.Id, new ProductoUpdateDto
        {
            Precio = 250.75m,
        });

        Assert.True(updateResult.Succeeded);

        var updated = await context.Productos.FindAsync(created.Id);
        Assert.NotNull(updated);
        Assert.Equal("Producto A", updated!.Nombre);
        Assert.Equal(1, updated.CategoriaId);
        Assert.Equal(250.75m, updated.Precio);
        Assert.Equal(originalFechaCreacion, updated.FechaCreacion);
        Assert.True(updated.FechaModificacion >= originalFechaCreacion);
    }

    [Fact]
    public async Task DeleteAsync_Should_SoftDeactivateRecord()
    {
        await using var context = BuildContext();
        var service = new GenericCrudService(context, new ReflectionObjectMapper());

        var createdResult = await service.AddAsync<ProveedorCreateDto, ProveedorDto, Proveedor>(new ProveedorCreateDto
        {
            Nombre = "Proveedor Test",
            Telefono = "2222-3333",
            Correo = "test@proveedor.com",
            Activo = true,
        });

        var created = createdResult.Data!;

        var deleteResult = await service.DeleteAsync<Proveedor>(created.Id);
        Assert.True(deleteResult.Succeeded);

        var deactivated = await context.Proveedores.FindAsync(created.Id);
        Assert.NotNull(deactivated);
        Assert.False(deactivated!.Activo);
    }
}
