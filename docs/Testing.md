# Guia de Testing

## Proyecto de pruebas

- Proyecto: `CrudGenerico.Tests`
- Framework: `xUnit`
- Tipo de pruebas actuales: unitarias

## Cobertura actual

- `ReflectionObjectMapperTests`
  - Mapeo de DTO -> Entidad
  - Actualizacion parcial sin sobreescribir nulos

- `EntityMetadataProviderTests`
  - Resolucion case-insensitive
  - Entidad inexistente retorna null
  - Validacion de entidades registradas

- `GenericCrudServiceTests`
  - Insercion con auditoria (`FechaCreacion`, `FechaModificacion`)
  - Update parcial
  - Eliminacion

## Ejecutar pruebas

Desde la raiz del workspace:

```powershell
dotnet test CrudGenerico.slnx
```

O solo el proyecto de pruebas:

```powershell
dotnet test .\CrudGenerico.Tests\CrudGenerico.Tests.csproj
```

## Sugerencias de siguientes pruebas

- Pruebas de integracion HTTP del `GenericEntityController`.
- Pruebas de validacion (400) por DTO invalido.
- Pruebas de errores de infraestructura (500 controlado).
- Pruebas contra SQL de desarrollo con fixtures dedicados.
