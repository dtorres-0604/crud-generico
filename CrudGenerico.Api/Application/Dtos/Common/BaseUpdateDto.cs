namespace CrudGenerico.Api.Application.Dtos.Common;

public abstract class BaseUpdateDto
{
    public bool? Activo { get; set; }

    public byte[]? RowVersion { get; set; }
}
