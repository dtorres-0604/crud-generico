using CrudGenerico.Api.Domain.Entities;

namespace CrudGenerico.Api.Infrastructure.Persistence;

public static class DbSeeder
{
    public static void Seed(AppDbContext context)
    {
        if (context.Sucursales.Any())
        {
            return;
        }

        var sucursalCentro = new Sucursal
        {
            Id = 1,
            Nombre = "Sucursal Centro",
            Ubicacion = "San Pedro",
            Activo = true,
        };

        var sucursalNorte = new Sucursal
        {
            Id = 2,
            Nombre = "Sucursal Norte",
            Ubicacion = "Heredia",
            Activo = true,
        };

        var categoriaElectro = new Categoria
        {
            Id = 1,
            Descripcion = "Electrodomesticos",
            Codigo = "ELEC",
            Activo = true,
        };

        var categoriaHogar = new Categoria
        {
            Id = 2,
            Descripcion = "Hogar",
            Codigo = "HOG",
            Activo = true,
        };

        context.Sucursales.AddRange(sucursalCentro, sucursalNorte);
        context.Categorias.AddRange(categoriaElectro, categoriaHogar);

        context.Supervisores.AddRange(
            new Supervisor
            {
                Id = 1,
                Nombre = "Ana Mora",
                Correo = "ana.mora@empresa.com",
                SucursalId = sucursalCentro.Id,
                Activo = true,
            },
            new Supervisor
            {
                Id = 2,
                Nombre = "Luis Soto",
                Correo = "luis.soto@empresa.com",
                SucursalId = sucursalNorte.Id,
                Activo = true,
            });

        context.Productos.AddRange(
            new Producto
            {
                Id = 1,
                Nombre = "Microondas",
                CategoriaId = categoriaElectro.Id,
                Precio = 199.99m,
                Activo = true,
            },
            new Producto
            {
                Id = 2,
                Nombre = "Licuadora",
                CategoriaId = categoriaElectro.Id,
                Precio = 89.50m,
                Activo = true,
            });

        context.Proveedores.AddRange(
            new Proveedor
            {
                Id = 1,
                Nombre = "Distribuidora Alfa",
                Telefono = "2222-1111",
                Correo = "ventas@alfa.com",
                Activo = true,
            },
            new Proveedor
            {
                Id = 2,
                Nombre = "Mayorista Beta",
                Telefono = "2255-7788",
                Correo = "contacto@beta.com",
                Activo = true,
            });

        context.SaveChanges();
    }
}
