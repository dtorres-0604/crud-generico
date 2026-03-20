using System.ComponentModel.DataAnnotations;
using CrudGenerico.Api.Application.Dtos.Common;

namespace CrudGenerico.Api.Application.Dtos;

public class ProductoCreateDto : BaseCreateDto
{
    [Required]
    [MaxLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    public int CategoriaId { get; set; }

    [Range(0, 999999999)]
    public decimal Precio { get; set; }
}

public class ProductoUpdateDto : BaseUpdateDto
{
    [MaxLength(120)]
    public string? Nombre { get; set; }

    public int? CategoriaId { get; set; }

    [Range(0, 999999999)]
    public decimal? Precio { get; set; }
}

public class ProductoDto : BaseReadDto
{
    public string Nombre { get; set; } = string.Empty;

    public int CategoriaId { get; set; }

    public decimal Precio { get; set; }
}
