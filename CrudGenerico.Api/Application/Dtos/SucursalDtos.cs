using System.ComponentModel.DataAnnotations;
using CrudGenerico.Api.Application.Dtos.Common;

namespace CrudGenerico.Api.Application.Dtos;

public class SucursalCreateDto : BaseCreateDto
{
    [Required]
    [MaxLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string Ubicacion { get; set; } = string.Empty;
}

public class SucursalUpdateDto : BaseUpdateDto
{
    [MaxLength(120)]
    public string? Nombre { get; set; }

    [MaxLength(120)]
    public string? Ubicacion { get; set; }
}

public class SucursalDto : BaseReadDto
{
    public string Nombre { get; set; } = string.Empty;

    public string Ubicacion { get; set; } = string.Empty;
}
