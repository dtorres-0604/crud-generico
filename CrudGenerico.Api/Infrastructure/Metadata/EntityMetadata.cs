namespace CrudGenerico.Api.Infrastructure.Metadata;

public sealed record EntityMetadata(
    string EntityName,
    Type EntityType,
    Type ReadDtoType,
    Type CreateDtoType,
    Type? UpdateDtoType,
    Type KeyType);
