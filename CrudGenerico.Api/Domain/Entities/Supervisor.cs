namespace CrudGenerico.Api.Domain.Entities;

public class Supervisor : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public int SucursalId { get; set; }
}
