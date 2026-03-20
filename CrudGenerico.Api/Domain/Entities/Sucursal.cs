namespace CrudGenerico.Api.Domain.Entities;

public class Sucursal : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;

    public string Ubicacion { get; set; } = string.Empty;
}
