using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PurinPudding.API.Models;

public class PedidoDetalle
{
    public int Id { get; set; }

    public int PedidoId { get; set; }

    public Pedido? Pedido { get; set; }

    public int ProductoId { get; set; }

    public Producto? Producto { get; set; }

    [Required]
    [MaxLength(150)]
    public string NombreProducto { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? ExtraSeleccionado { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal PrecioUnitario { get; set; }

    public int Cantidad { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Subtotal { get; set; }
}
