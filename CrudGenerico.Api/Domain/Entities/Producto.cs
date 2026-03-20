namespace CrudGenerico.Api.Domain.Entities;

public class Producto : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;

    public int CategoriaId { get; set; }

    public decimal Precio { get; set; }
}
