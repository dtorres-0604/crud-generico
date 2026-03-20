# CRUD Generico Basado en Metadatos (.NET 8)

API REST generica para manejar CRUD de multiples entidades sin duplicar controladores/servicios por modulo.

## Arquitectura

El proyecto esta organizado en capas:

- `Domain`: entidades del dominio
- `Application`: DTOs, mapeo y servicio CRUD generico
- `Infrastructure`: persistencia EF Core, metadatos dinamicos y Swagger
- `Controllers`: controlador generico de entrada HTTP

## Patron de diseno usado

Se combinan varios patrones:

- `Generic Service + Generic Controller`: un solo flujo CRUD reutilizable para todas las entidades.
- `Metadata Registry`: `EntityMetadataProvider` actua como registro de tipos (entidad y DTOs) por `entityName`.
- `Strategy via Metadata`: la estrategia de tipos se resuelve en runtime con metadatos.
- `Repository implícito de EF Core`: `DbSet<TEntity>` hace el rol de repositorio por entidad.

En terminos practicos, es una arquitectura por capas con un motor CRUD generico basado en metadatos.

## Endpoints

- `GET /api/entity/{entityName}`
- `GET /api/entity/{entityName}/{id}`
- `POST /api/entity/{entityName}`
- `PUT /api/entity/{entityName}/{id}`
- `DELETE /api/entity/{entityName}/{id}`

## Base de datos

- SQL Server con prefijo de tablas `DT` (`DTCategoria`, `DTProducto`, etc.).
- Variables esperadas:
  - `FS_SQL_SERVER`
  - `FS_SQL_USER`
  - `FS_SQL_PASSWORD`
  - `FS_SQL_DATABASE`

## Migraciones

Crear migracion:

```powershell
dotnet tool run dotnet-ef migrations add NombreMigracion --project CrudGenerico.Api/CrudGenerico.Api.csproj --startup-project CrudGenerico.Api/CrudGenerico.Api.csproj --output-dir Infrastructure/Persistence/Migrations
```

Aplicar migraciones:

```powershell
dotnet tool run dotnet-ef database update --project CrudGenerico.Api/CrudGenerico.Api.csproj --startup-project CrudGenerico.Api/CrudGenerico.Api.csproj
```

## Ejecutar API en SQL real

```powershell
$env:FS_SQL_SERVER='192.168.1.33'
$env:FS_SQL_USER='desarrollo'
$env:FS_SQL_PASSWORD='dsrcorp'
$env:FS_SQL_DATABASE='AcademiaFarsiman'
dotnet run --no-launch-profile --project .\CrudGenerico.Api\CrudGenerico.Api.csproj --urls http://localhost:5099
```

## Testing

Ver guia completa en `docs/Testing.md`.
