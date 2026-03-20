using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CrudGenerico.Api.Infrastructure.Persistence;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var server = Environment.GetEnvironmentVariable("FS_SQL_SERVER")
            ?? ".";
        var user = Environment.GetEnvironmentVariable("FS_SQL_USER") ?? "sa";
        var password = Environment.GetEnvironmentVariable("FS_SQL_PASSWORD") ?? "Your_password123";
        var database = Environment.GetEnvironmentVariable("FS_SQL_DATABASE") ?? "AcademiaFarsiman";

        var connectionStringBuilder = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder
        {
            DataSource = server,
            InitialCatalog = database,
            UserID = user,
            Password = password,
            TrustServerCertificate = true,
            Encrypt = false,
            MultipleActiveResultSets = true,
        };

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseSqlServer(connectionStringBuilder.ConnectionString);

        return new AppDbContext(optionsBuilder.Options);
    }
}
