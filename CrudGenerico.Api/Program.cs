using CrudGenerico.Api.Infrastructure.DependencyInjection;
using CrudGenerico.Api.Infrastructure.Persistence;
using CrudGenerico.Api.Infrastructure.Swagger;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
var sqlServer = builder.Configuration["FS_SQL_SERVER"];
var sqlUser = builder.Configuration["FS_SQL_USER"];
var sqlPassword = builder.Configuration["FS_SQL_PASSWORD"];
var sqlDatabase = builder.Configuration["FS_SQL_DATABASE"];
var useInMemory = string.Equals(
    builder.Configuration["FS_USE_INMEMORY"],
    "true",
    StringComparison.OrdinalIgnoreCase);

var hasSqlConfiguration = !string.IsNullOrWhiteSpace(sqlServer)
    && !string.IsNullOrWhiteSpace(sqlUser)
    && !string.IsNullOrWhiteSpace(sqlPassword)
    && !string.IsNullOrWhiteSpace(sqlDatabase);

builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (hasSqlConfiguration)
    {
        var connectionString = BuildSqlConnectionString(sqlServer!, sqlDatabase!, sqlUser!, sqlPassword!);
        options.UseSqlServer(connectionString);
    }
    else if (useInMemory)
    {
        options.UseInMemoryDatabase("CrudGenericoDb");
    }
    else
    {
        throw new InvalidOperationException(
            "No hay configuracion SQL valida. Defina FS_SQL_SERVER, FS_SQL_USER, FS_SQL_PASSWORD y FS_SQL_DATABASE. " +
            "Use FS_USE_INMEMORY=true solo si desea modo local en memoria.");
    }
});
builder.Services.AddGenericCrudCore();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.OperationFilter<GenericEntityRequestBodyOperationFilter>();
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider
        .GetRequiredService<ILoggerFactory>()
        .CreateLogger("Startup");
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (dbContext.Database.IsInMemory())
    {
        DbSeeder.Seed(dbContext);
        logger.LogInformation("DB InMemory activa. Se aplico semilla inicial.");
    }
    else
    {
        logger.LogInformation("DB SQL Server activa. No se aplico semilla inicial.");
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();

static string BuildSqlConnectionString(string server, string database, string user, string password)
{
    var builder = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder
    {
        DataSource = server,
        InitialCatalog = database,
        UserID = user,
        Password = password,
        TrustServerCertificate = true,
        Encrypt = false,
        MultipleActiveResultSets = true,
    };

    return builder.ConnectionString;
}
