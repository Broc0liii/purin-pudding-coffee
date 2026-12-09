using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PurinPudding.API.Models;

public class ExtraProducto
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Column(TypeName = "decimal(10,2)")]
    public decimal PrecioAdicional { get; set; }

    public int ProductoId { get; set; }

    public Producto? Producto { get; set; }
}
