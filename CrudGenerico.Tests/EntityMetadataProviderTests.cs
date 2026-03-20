using CrudGenerico.Api.Infrastructure.Metadata;

namespace CrudGenerico.Tests;

public class EntityMetadataProviderTests
{
    private readonly EntityMetadataProvider _provider = new();

    [Fact]
    public void GetByName_Should_BeCaseInsensitive()
    {
        var metadata = _provider.GetByName("PrOdUcTo");

        Assert.NotNull(metadata);
        Assert.Equal("producto", metadata!.EntityName);
        Assert.Equal(typeof(int), metadata.KeyType);
    }

    [Fact]
    public void GetByName_Should_ReturnNull_WhenEntityDoesNotExist()
    {
        var metadata = _provider.GetByName("inventario");

        Assert.Null(metadata);
    }

    [Fact]
    public void GetAll_Should_ExposeRegisteredEntities()
    {
        var all = _provider.GetAll();

        Assert.NotEmpty(all);
        Assert.Contains(all, x => x.EntityName == "categoria");
        Assert.Contains(all, x => x.EntityName == "producto");
        Assert.Contains(all, x => x.EntityName == "proveedor");
    }
}
