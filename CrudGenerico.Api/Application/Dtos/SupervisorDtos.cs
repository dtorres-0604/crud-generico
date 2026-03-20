using System.ComponentModel.DataAnnotations;
using CrudGenerico.Api.Application.Dtos.Common;

namespace CrudGenerico.Api.Application.Dtos;

public class SupervisorCreateDto : BaseCreateDto
{
    [Required]
    [MaxLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Correo { get; set; } = string.Empty;

    [Required]
    public int SucursalId { get; set; }
}

public class SupervisorUpdateDto : BaseUpdateDto
{
    [MaxLength(120)]
    public string? Nombre { get; set; }

    [EmailAddress]
    public string? Correo { get; set; }

    public int? SucursalId { get; set; }
}

public class SupervisorDto : BaseReadDto
{
    public string Nombre { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public int SucursalId { get; set; }
}
