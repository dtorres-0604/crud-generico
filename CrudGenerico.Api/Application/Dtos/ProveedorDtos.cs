using System.ComponentModel.DataAnnotations;
using CrudGenerico.Api.Application.Dtos.Common;

namespace CrudGenerico.Api.Application.Dtos;

public class ProveedorCreateDto : BaseCreateDto
{
    [Required]
    [MaxLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string Telefono { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Correo { get; set; } = string.Empty;
}

public class ProveedorUpdateDto : BaseUpdateDto
{
    [MaxLength(120)]
    public string? Nombre { get; set; }

    [MaxLength(30)]
    public string? Telefono { get; set; }

    [EmailAddress]
    public string? Correo { get; set; }
}

public class ProveedorDto : BaseReadDto
{
    public string Nombre { get; set; } = string.Empty;

    public string Telefono { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;
}
