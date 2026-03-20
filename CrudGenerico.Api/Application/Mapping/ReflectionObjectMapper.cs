using System.Globalization;
using System.Reflection;

namespace CrudGenerico.Api.Application.Mapping;

public class ReflectionObjectMapper : IObjectMapper
{
    public TTarget Map<TTarget>(object source) where TTarget : new()
    {
        var target = new TTarget();
        CopyProperties(source, target, ignoreNulls: false);
        return target;
    }

    public object Map(object source, Type targetType)
    {
        var target = Activator.CreateInstance(targetType)
            ?? throw new InvalidOperationException($"No se pudo crear instancia de {targetType.Name}.");

        CopyProperties(source, target, ignoreNulls: false);
        return target;
    }

    public void ApplyNonNull(object source, object target)
    {
        CopyProperties(source, target, ignoreNulls: true);
    }

    private static void CopyProperties(object source, object target, bool ignoreNulls)
    {
        var sourceProperties = source.GetType()
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanRead)
            .ToArray();

        var targetProperties = target.GetType()
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanWrite)
            .ToDictionary(p => p.Name, StringComparer.OrdinalIgnoreCase);

        foreach (var sourceProp in sourceProperties)
        {
            if (ignoreNulls && sourceProp.Name.Equals("RowVersion", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (!targetProperties.TryGetValue(sourceProp.Name, out var targetProp))
            {
                continue;
            }

            var sourceValue = sourceProp.GetValue(source);
            if (sourceValue is null && ignoreNulls)
            {
                continue;
            }

            if (!TryConvertValue(sourceValue, targetProp.PropertyType, out var converted))
            {
                continue;
            }

            targetProp.SetValue(target, converted);
        }
    }

    private static bool TryConvertValue(object? value, Type targetType, out object? converted)
    {
        converted = null;

        if (value is null)
        {
            if (!targetType.IsValueType || Nullable.GetUnderlyingType(targetType) is not null)
            {
                converted = null;
                return true;
            }

            return false;
        }

        var destinationType = Nullable.GetUnderlyingType(targetType) ?? targetType;

        if (destinationType.IsInstanceOfType(value))
        {
            converted = value;
            return true;
        }

        if (destinationType == typeof(Guid))
        {
            if (Guid.TryParse(value.ToString(), out var guidValue))
            {
                converted = guidValue;
                return true;
            }

            return false;
        }

        if (destinationType.IsEnum)
        {
            try
            {
                converted = Enum.Parse(destinationType, value.ToString()!, ignoreCase: true);
                return true;
            }
            catch
            {
                return false;
            }
        }

        try
        {
            converted = Convert.ChangeType(value, destinationType, CultureInfo.InvariantCulture);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
