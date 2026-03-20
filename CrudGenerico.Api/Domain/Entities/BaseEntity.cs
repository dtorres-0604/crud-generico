namespace CrudGenerico.Api.Domain.Entities;

public abstract class BaseEntity
{
    public int Id { get; set; }

    public bool Activo { get; set; } = true;

    public DateTime FechaCreacion { get; set; }

    public DateTime FechaModificacion { get; set; }

    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}
