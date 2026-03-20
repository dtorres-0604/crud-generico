# Bitacora de Trabajo - CRUD Generico Basado en Metadatos

Fecha: 2026-03-18
Proyecto: CrudGenerico (.NET 8)

## Objetivo
Construir desde cero una API con servicio y controlador genericos para manejar CRUD de multiples entidades usando metadatos dinamicos por nombre de entidad.

## Resumen Ejecutivo
Se implemento una solucion funcional en .NET 8 con:
- Endpoint generico: /api/entity/{entityName}
- Operaciones: GET, GET/{id}, POST, PUT/{id}, DELETE/{id}
- Resolucion dinamica de tipos DTO/Entidad por metadatos
- Soporte de actualizacion parcial en PUT conservando campos no enviados
- Persistencia en memoria con EF Core InMemory
- Documentacion Swagger para request body dinamico

## Etapas Realizadas

### 1) Inicializacion del proyecto
- Se creo la solucion y proyecto API en .NET 8.
- Se ajusto el uso del archivo de solucion generado (.slnx).
- Se valido compilacion inicial exitosa.

### 2) Limpieza del template base
- Se elimino WeatherForecastController y WeatherForecast.
- Se preparo Program.cs para arquitectura propia del ejercicio.

### 3) Configuracion de infraestructura
- Se agrego EF Core InMemory en el csproj.
- Se creo AppDbContext con DbSet de:
  - Sucursales
  - Supervisores
  - Productos
  - Categorias
  - Proveedores
- Se agrego seeder de datos iniciales (DbSeeder).

### 4) Definicion del dominio y contratos
- Se crearon entidades:
  - Sucursal
  - Supervisor
  - Producto
  - Categoria
  - Proveedor
- Se crearon DTOs por entidad para:
  - Create
  - Update
  - Read
- Se incluyo validacion con DataAnnotations.

### 5) Motor generico de aplicacion
- Se definio IGenericCrudService con metodos genericos:
  - GetAllAsync<TDto, TEntity>()
  - GetByIdAsync<TDto, TEntity>(object id)
  - AddAsync<TDto, TEntity>(TDto dto)
  - UpdateAsync<TDto, TEntity>(object id, TDto dto)
  - DeleteAsync<TEntity>(object id)
- Se implemento GenericCrudService usando EF Core y mapeo por reflexion.

### 6) Mapeo dinamico
- Se creo IObjectMapper y ReflectionObjectMapper.
- Se implemento copia de propiedades por nombre (case-insensitive).
- Para Update se aplica solo valores no nulos (parcial).

### 7) Metadatos por entidad
- Se creo EntityMetadata, IEntityMetadataProvider y EntityMetadataProvider.
- Se registro mapa por entityName con:
  - EntityType
  - ReadDtoType
  - CreateDtoType
  - UpdateDtoType
  - KeyType

### 8) Controlador generico
- Se implemento GenericEntityController con ruta:
  - /api/entity/{entityName}
- Manejo dinamico de:
  - Resolucion de tipos
  - Conversion de id (Guid/int)
  - Deserializacion de body JsonElement al DTO correcto
  - Validacion y respuestas HTTP estandar

### 9) Swagger dinamico
- Se agrego GenericEntityRequestBodyOperationFilter.
- En POST y PUT se documenta request body como oneOf de DTOs segun metadatos.

### 10) Registro DI y pipeline
- Program.cs quedo configurado con:
  - DbContext InMemory
  - IObjectMapper
  - IGenericCrudService
  - IEntityMetadataProvider
  - Swagger + OperationFilter
  - Seed de datos al iniciar

### 11) Correcciones de calidad y analizadores
- app.Run() actualizado a await app.RunAsync().
- Ajustes en AppDbContext para evitar alertas del analizador.
- Ajuste en ReflectionObjectMapper (IsInstanceOfType).
- Mensaje de error interno consolidado en constante.

## Casos Probados

### Caso 1: Crear sucursal
POST /api/entity/sucursal
Resultado: correcto (201), retorna entidad creada.

### Caso 2: Actualizar parcialmente producto
PUT /api/entity/producto/9b173b59-6c32-4d4b-bba8-2d6b31a617ce
Body: { "precio": 250.75 }
Resultado: correcto, solo cambia precio; nombre/categoria/activo se conservan.

### Caso 3: Obtener supervisores
GET /api/entity/supervisor
Resultado: correcto, devuelve listado esperado.

### Caso 4: Obtener proveedor por id
GET /api/entity/proveedor/1
Resultado: correcto.

### Caso 5: Eliminar categoria
DELETE /api/entity/categoria/5b29b510-62d7-4f84-9a40-d57d38b896b9
Resultado: correcto; luego GET devuelve 404.

## Estado Final
- Compilacion: exitosa
- Errores de IDE: sin errores reportados
- API generica: operativa
- Requisitos clave del ejercicio: cubiertos

## Archivos clave
- CrudGenerico.Api/Program.cs
- CrudGenerico.Api/Controllers/GenericEntityController.cs
- CrudGenerico.Api/Application/Services/IGenericCrudService.cs
- CrudGenerico.Api/Application/Services/GenericCrudService.cs
- CrudGenerico.Api/Infrastructure/Metadata/EntityMetadataProvider.cs
- CrudGenerico.Api/Application/Mapping/ReflectionObjectMapper.cs
- CrudGenerico.Api/Infrastructure/Swagger/GenericEntityRequestBodyOperationFilter.cs
- CrudGenerico.Api/Infrastructure/Persistence/AppDbContext.cs
- CrudGenerico.Api/Infrastructure/Persistence/DbSeeder.cs

## Proximos pasos sugeridos
1. Estandarizar un contrato unico de respuesta (ApiResponse).
2. Agregar pruebas automatizadas (unitarias e integracion).
3. Agregar paginacion/filtro/ordenamiento en GET all.
4. Migrar de InMemory a SQL Server/PostgreSQL si se requiere persistencia real.

## Actualizacion de requisitos (2026-03-18)
- Se retiro por completo el ejemplo de Person del dominio y metadatos.
- Se estandarizo en todas las entidades:
  - Id numerico (int)
  - Activo
  - FechaCreacion
  - FechaModificacion
- Se incorporo una base comun `AuditableEntity` para evitar duplicacion.
- Se actualizo el contexto EF para asignar automaticamente fechas en Create/Update.
- Se actualizaron DTOs y metadatos para reflejar la nueva regla de llaves numericas.

## Migraciones EF (2026-03-18)
- Se agrego soporte de migraciones EF Core (`Microsoft.EntityFrameworkCore.Design`).
- Se instalo herramienta local `dotnet-ef` via `dotnet-tools.json`.
- Se creo migracion inicial:
  - `InitialCreateDT`
  - ruta: `CrudGenerico.Api/Infrastructure/Persistence/Migrations`
- La migracion genera tablas en esquema `dbo` con prefijo `DT`:
  - `DTSucursal`
  - `DTSupervisor`
  - `DTProducto`
  - `DTCategoria`
  - `DTProveedor`

## Testing y documentacion (2026-03-18)
- Se creo proyecto de pruebas `CrudGenerico.Tests` con xUnit.
- Se agregaron pruebas unitarias para:
  - `ReflectionObjectMapper`
  - `EntityMetadataProvider`
  - `GenericCrudService` (con EF InMemory)
- Resultado de pruebas: 8/8 exitosas.
- Se agrego documentacion tecnica en:
  - `README.md`
  - `docs/Testing.md`
- Se documento el patron de arquitectura y el flujo de migraciones/testing para nuevos integrantes.

## Refactor de arquitectura solicitado (2026-03-18)
- `AuditableEntity` fue renombrada a `BaseEntity`.
- Se agrego soporte de concurrencia optimista con `RowVersion`.
- Se implemento `OperationResult` / `OperationResult<T>` para estandarizar resultados por operacion.
- Se cambio `DELETE` a desactivacion logica (soft delete) para mantener trazabilidad.
- Se unificaron DTOs con clases base por operacion:
  - `BaseCreateDto`
  - `BaseUpdateDto`
  - `BaseReadDto`
- Se agrego extension de DI generica (`AddGenericCrudCore`) para registrar servicios una sola vez.
