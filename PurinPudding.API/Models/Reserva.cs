using System.ComponentModel.DataAnnotations;

namespace PurinPudding.API.Models;

public class Reserva
{
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Correo { get; set; } = string.Empty;

    public DateOnly Fecha { get; set; }

    [Required]
    [MaxLength(20)]
    public string Hora { get; set; } = string.Empty;

    public int NumeroPersonas { get; set; }

    [MaxLength(500)]
    public string? Notas { get; set; }

    [Required]
    [MaxLength(30)]
    public string Estado { get; set; } = "Pendiente";

    public DateTime FechaCreacion { get; set; } = DateTime.Now;
}
