using System.ComponentModel.DataAnnotations;

namespace PurinPudding.API.DTOs;

public class CrearReservaDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo no es válido.")]
    [MaxLength(150)]
    public string Correo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha es obligatoria.")]
    public DateOnly Fecha { get; set; }

    [Required(ErrorMessage = "La hora es obligatoria.")]
    [MaxLength(20)]
    public string Hora { get; set; } = string.Empty;

    [Required]
    [Range(1, 6, ErrorMessage = "El número de personas debe ser entre 1 y 6.")]
    public int NumeroPersonas { get; set; }

    [MaxLength(500)]
    public string? Notas { get; set; }
}

public class ReservaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public DateOnly Fecha { get; set; }
    public string Hora { get; set; } = string.Empty;
    public int NumeroPersonas { get; set; }
    public string? Notas { get; set; }
    public string Estado { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
}

public class ReservaCreadaDto
{
    public string Mensaje { get; set; } = string.Empty;
    public ReservaDto Reserva { get; set; } = new();
}

public class ActualizarEstadoReservaDto
{
    [Required(ErrorMessage = "El estado es obligatorio.")]
    [MaxLength(30)]
    public string Estado { get; set; } = string.Empty;
}
