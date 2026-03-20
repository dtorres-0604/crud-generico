using System.ComponentModel.DataAnnotations;
using CrudGenerico.Api.Application.Dtos.Common;

namespace CrudGenerico.Api.Application.Dtos;

public class CategoriaCreateDto : BaseCreateDto
{
    [Required]
    [MaxLength(160)]
    public string Descripcion { get; set; } = string.Empty;

    [Required]
    [MaxLength(60)]
    public string Codigo { get; set; } = string.Empty;
}

public class CategoriaUpdateDto : BaseUpdateDto
{
    [MaxLength(160)]
    public string? Descripcion { get; set; }

    [MaxLength(60)]
    public string? Codigo { get; set; }
}

public class CategoriaDto : BaseReadDto
{
    public string Descripcion { get; set; } = string.Empty;

    public string Codigo { get; set; } = string.Empty;
}
