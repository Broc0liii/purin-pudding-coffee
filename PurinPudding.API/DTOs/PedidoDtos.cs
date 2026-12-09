using System.ComponentModel.DataAnnotations;

namespace PurinPudding.API.DTOs;

public class CrearPedidoItemDto
{
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "El producto es obligatorio.")]
    public int ProductoId { get; set; }

    public int? ExtraId { get; set; }

    [Required]
    [Range(1, 50, ErrorMessage = "La cantidad debe ser entre 1 y 50.")]
    public int Cantidad { get; set; }
}

public class CrearPedidoDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(150)]
    public string NombreCliente { get; set; } = string.Empty;

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [MaxLength(30)]
    public string Telefono { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo no es válido.")]
    [MaxLength(150)]
    public string Correo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El tipo de recogida es obligatorio.")]
    [MaxLength(50)]
    public string TipoRecogida { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? HoraRecogida { get; set; }

    [Required(ErrorMessage = "El método de pago es obligatorio.")]
    [MaxLength(50)]
    public string MetodoPago { get; set; } = string.Empty;

    [Required(ErrorMessage = "El carrito no puede estar vacío.")]
    [MinLength(1, ErrorMessage = "El carrito no puede estar vacío.")]
    public List<CrearPedidoItemDto> Items { get; set; } = new();
}

public class PedidoDetalleDto
{
    public int ProductoId { get; set; }
    public string NombreProducto { get; set; } = string.Empty;
    public string? ExtraSeleccionado { get; set; }
    public decimal PrecioUnitario { get; set; }
    public int Cantidad { get; set; }
    public decimal Subtotal { get; set; }
}

public class PedidoDto
{
    public int Id { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string NombreCliente { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string TipoRecogida { get; set; } = string.Empty;
    public string? HoraRecogida { get; set; }
    public string MetodoPago { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public DateTime FechaCreacion { get; set; }
    public List<PedidoDetalleDto> Detalles { get; set; } = new();
}

public class ActualizarEstadoPedidoDto
{
    [Required(ErrorMessage = "El estado es obligatorio.")]
    [MaxLength(30)]
    public string Estado { get; set; } = string.Empty;
}
