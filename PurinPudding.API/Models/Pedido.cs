using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PurinPudding.API.Models;

public class Pedido
{
    public int Id { get; set; }

    [Required]
    [MaxLength(20)]
    public string Folio { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string NombreCliente { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string Telefono { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Correo { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string TipoRecogida { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? HoraRecogida { get; set; }

    [Required]
    [MaxLength(50)]
    public string MetodoPago { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string Estado { get; set; } = "Confirmado";

    [Column(TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }

    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    public ICollection<PedidoDetalle> Detalles { get; set; } = new List<PedidoDetalle>();
}
