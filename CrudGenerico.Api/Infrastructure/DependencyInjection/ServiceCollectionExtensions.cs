using CrudGenerico.Api.Application.Mapping;
using CrudGenerico.Api.Application.Services;
using CrudGenerico.Api.Infrastructure.Metadata;
using Microsoft.Extensions.DependencyInjection;

namespace CrudGenerico.Api.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddGenericCrudCore(this IServiceCollection services)
    {
        services.AddScoped<IObjectMapper, ReflectionObjectMapper>();
        services.AddScoped<IGenericCrudService, GenericCrudService>();
        services.AddSingleton<IEntityMetadataProvider, EntityMetadataProvider>();

        return services;
    }
}
