namespace CrudGenerico.Api.Application.Dtos.Common;

public abstract class BaseReadDto
{
    public int Id { get; set; }

    public bool Activo { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime FechaModificacion { get; set; }

    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}
