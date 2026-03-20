namespace CrudGenerico.Api.Infrastructure.Metadata;

public interface IEntityMetadataProvider
{
    EntityMetadata? GetByName(string entityName);

    IReadOnlyCollection<EntityMetadata> GetAll();
}
