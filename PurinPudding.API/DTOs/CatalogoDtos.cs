using System.ComponentModel.DataAnnotations;

namespace PurinPudding.API.DTOs;

public class CategoriaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int Orden { get; set; }
}

public class ExtraDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal PrecioAdicional { get; set; }
}

public class CrearExtraDto
{
    [Required(ErrorMessage = "El nombre del extra es obligatorio.")]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Range(0, 10000, ErrorMessage = "El precio adicional no puede ser negativo.")]
    public decimal PrecioAdicional { get; set; }
}

public class ProductoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Etiqueta { get; set; } = string.Empty;
    public string DescripcionCorta { get; set; } = string.Empty;
    public string DescripcionLarga { get; set; } = string.Empty;
    public string DatoDulce { get; set; } = string.Empty;
    public string Alergenos { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public string ImagenUrl { get; set; } = string.Empty;
    public bool Disponible { get; set; }
    public bool Destacado { get; set; }
    public int CategoriaId { get; set; }
    public string CategoriaNombre { get; set; } = string.Empty;
    public List<ExtraDto> Extras { get; set; } = new();
}

public class GuardarProductoDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Etiqueta { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción corta es obligatoria.")]
    [MaxLength(250)]
    public string DescripcionCorta { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string DescripcionLarga { get; set; } = string.Empty;

    [MaxLength(500)]
    public string DatoDulce { get; set; } = string.Empty;

    [MaxLength(300)]
    public string Alergenos { get; set; } = string.Empty;

    [Required]
    [Range(typeof(decimal), "0.01", "100000", ErrorMessage = "El precio debe ser mayor a 0.")]
    public decimal Precio { get; set; }

    [MaxLength(500)]
    public string ImagenUrl { get; set; } = string.Empty;

    public bool Disponible { get; set; } = true;

    public bool Destacado { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "La categoría es obligatoria.")]
    public int CategoriaId { get; set; }

    public List<CrearExtraDto>? Extras { get; set; }
}

public class ActualizarDisponibilidadDto
{
    public bool? Disponible { get; set; }
}
