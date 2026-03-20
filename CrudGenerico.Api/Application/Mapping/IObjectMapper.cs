namespace CrudGenerico.Api.Application.Mapping;

public interface IObjectMapper
{
    TTarget Map<TTarget>(object source) where TTarget : new();

    object Map(object source, Type targetType);

    void ApplyNonNull(object source, object target);
}
