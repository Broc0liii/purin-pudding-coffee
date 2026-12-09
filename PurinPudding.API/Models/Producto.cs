using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PurinPudding.API.Models;

public class Producto
{
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Etiqueta { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string DescripcionCorta { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string DescripcionLarga { get; set; } = string.Empty;

    [MaxLength(500)]
    public string DatoDulce { get; set; } = string.Empty;

    [MaxLength(300)]
    public string Alergenos { get; set; } = string.Empty;

    [Column(TypeName = "decimal(10,2)")]
    public decimal Precio { get; set; }

    [MaxLength(500)]
    public string ImagenUrl { get; set; } = string.Empty;

    public bool Disponible { get; set; } = true;

    public bool Destacado { get; set; }

    public int CategoriaId { get; set; }

    public Categoria? Categoria { get; set; }

    public ICollection<ExtraProducto> Extras { get; set; } = new List<ExtraProducto>();
}
