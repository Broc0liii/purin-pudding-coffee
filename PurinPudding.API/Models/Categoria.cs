using System.ComponentModel.DataAnnotations;

namespace PurinPudding.API.Models;

public class Categoria
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    public int Orden { get; set; }

    public ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
