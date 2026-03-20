using CrudGenerico.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CrudGenerico.Api.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Sucursal> Sucursales { get; set; } = null!;

    public DbSet<Supervisor> Supervisores { get; set; } = null!;

    public DbSet<Producto> Productos { get; set; } = null!;

    public DbSet<Categoria> Categorias { get; set; } = null!;

    public DbSet<Proveedor> Proveedores { get; set; } = null!;

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditValues();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        ApplyAuditValues();
        return base.SaveChanges();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("dbo");

        var prefix = Environment.GetEnvironmentVariable("FS_SQL_TABLE_PREFIX") ?? "DT";

        modelBuilder.Entity<Sucursal>().ToTable($"{prefix}Sucursal", "dbo");
        modelBuilder.Entity<Supervisor>().ToTable($"{prefix}Supervisor", "dbo");
        modelBuilder.Entity<Producto>().ToTable($"{prefix}Producto", "dbo");
        modelBuilder.Entity<Categoria>().ToTable($"{prefix}Categoria", "dbo");
        modelBuilder.Entity<Proveedor>().ToTable($"{prefix}Proveedor", "dbo");

        modelBuilder.Entity<Producto>()
            .Property(x => x.Precio)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Sucursal>().Property(x => x.RowVersion).IsRowVersion();
        modelBuilder.Entity<Supervisor>().Property(x => x.RowVersion).IsRowVersion();
        modelBuilder.Entity<Producto>().Property(x => x.RowVersion).IsRowVersion();
        modelBuilder.Entity<Categoria>().Property(x => x.RowVersion).IsRowVersion();
        modelBuilder.Entity<Proveedor>().Property(x => x.RowVersion).IsRowVersion();

        base.OnModelCreating(modelBuilder);
    }

    private void ApplyAuditValues()
    {
        var utcNow = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                if (entry.Entity.FechaCreacion == default)
                {
                    entry.Entity.FechaCreacion = utcNow;
                }

                entry.Entity.FechaModificacion = utcNow;
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Property(x => x.FechaCreacion).IsModified = false;
                entry.Entity.FechaModificacion = utcNow;
            }
        }
    }
}
