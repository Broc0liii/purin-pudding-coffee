using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using PurinPudding.API.Data;
using PurinPudding.API.DTOs;
using PurinPudding.API.Models;

namespace PurinPudding.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private readonly AppDbContext _contexto;

    public ProductosController(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductoDto>>> GetProductos(
        [FromQuery] int? categoriaId,
        [FromQuery] bool? destacados,
        [FromQuery] bool? soloDisponibles)
    {
        var consulta = _contexto.Productos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Include(p => p.Extras)
            .AsQueryable();

        if (categoriaId.HasValue)
        {
            consulta = consulta.Where(p => p.CategoriaId == categoriaId.Value);
        }

        if (destacados == true)
        {
            consulta = consulta.Where(p => p.Destacado);
        }

        if (soloDisponibles == true)
        {
            consulta = consulta.Where(p => p.Disponible);
        }

        var productos = await consulta.OrderBy(p => p.Id).ToListAsync();
        var resultado = new List<ProductoDto>();

        foreach (var producto in productos)
        {
            resultado.Add(ConvertirADto(producto));
        }

        return Ok(resultado);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductoDto>> GetProducto(int id)
    {
        var producto = await _contexto.Productos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Include(p => p.Extras)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (producto is null)
        {
            return NotFound(new { mensaje = "Producto no encontrado." });
        }

        return Ok(ConvertirADto(producto));
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ProductoDto>> CrearProducto([FromBody] GuardarProductoDto dto)
    {
        var categoria = await _contexto.Categorias.FindAsync(dto.CategoriaId);
        if (categoria is null)
        {
            return BadRequest(new { mensaje = "La categoría seleccionada no existe." });
        }

        var extras = new List<ExtraProducto>();
        if (dto.Extras is not null)
        {
            foreach (var extraDto in dto.Extras)
            {
                extras.Add(new ExtraProducto
                {
                    Nombre = extraDto.Nombre.Trim(),
                    PrecioAdicional = extraDto.PrecioAdicional
                });
            }
        }

        var producto = new Producto
        {
            Nombre = dto.Nombre.Trim(),
            Etiqueta = dto.Etiqueta.Trim(),
            DescripcionCorta = dto.DescripcionCorta.Trim(),
            DescripcionLarga = dto.DescripcionLarga.Trim(),
            DatoDulce = dto.DatoDulce.Trim(),
            Alergenos = dto.Alergenos.Trim(),
            Precio = dto.Precio,
            ImagenUrl = dto.ImagenUrl.Trim(),
            Disponible = dto.Disponible,
            Destacado = dto.Destacado,
            CategoriaId = dto.CategoriaId,
            Categoria = categoria,
            Extras = extras
        };

        _contexto.Productos.Add(producto);
        await _contexto.SaveChangesAsync();

        return CreatedAtAction(nameof(GetProducto), new { id = producto.Id }, ConvertirADto(producto));
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProductoDto>> ActualizarProducto(int id, [FromBody] GuardarProductoDto dto)
    {
        var producto = await _contexto.Productos
            .Include(p => p.Extras)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (producto is null)
        {
            return NotFound(new { mensaje = "Producto no encontrado." });
        }

        var categoria = await _contexto.Categorias.FindAsync(dto.CategoriaId);
        if (categoria is null)
        {
            return BadRequest(new { mensaje = "La categoría seleccionada no existe." });
        }

        producto.Nombre = dto.Nombre.Trim();
        producto.Etiqueta = dto.Etiqueta.Trim();
        producto.DescripcionCorta = dto.DescripcionCorta.Trim();
        producto.DescripcionLarga = dto.DescripcionLarga.Trim();
        producto.DatoDulce = dto.DatoDulce.Trim();
        producto.Alergenos = dto.Alergenos.Trim();
        producto.Precio = dto.Precio;
        producto.ImagenUrl = dto.ImagenUrl.Trim();
        producto.Disponible = dto.Disponible;
        producto.Destacado = dto.Destacado;
        producto.CategoriaId = dto.CategoriaId;
        producto.Categoria = categoria;

        if (dto.Extras is not null)
        {
            _contexto.ExtrasProducto.RemoveRange(producto.Extras);

            var nuevosExtras = new List<ExtraProducto>();
            foreach (var extraDto in dto.Extras)
            {
                nuevosExtras.Add(new ExtraProducto
                {
                    Nombre = extraDto.Nombre.Trim(),
                    PrecioAdicional = extraDto.PrecioAdicional,
                    ProductoId = producto.Id
                });
            }

            producto.Extras = nuevosExtras;
        }

        await _contexto.SaveChangesAsync();

        return Ok(ConvertirADto(producto));
    }

    [Authorize]
    [HttpPatch("{id:int}/disponibilidad")]
    public async Task<ActionResult<ProductoDto>> CambiarDisponibilidad(
        int id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] ActualizarDisponibilidadDto? dto = null)
    {
        var producto = await _contexto.Productos
            .Include(p => p.Categoria)
            .Include(p => p.Extras)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (producto is null)
        {
            return NotFound(new { mensaje = "Producto no encontrado." });
        }

        producto.Disponible = dto?.Disponible ?? !producto.Disponible;
        await _contexto.SaveChangesAsync();

        return Ok(ConvertirADto(producto));
    }

    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> EliminarProducto(int id)
    {
        var producto = await _contexto.Productos.FindAsync(id);
        if (producto is null)
        {
            return NotFound(new { mensaje = "Producto no encontrado." });
        }

        var tienePedidos = await _contexto.PedidoDetalles.AnyAsync(d => d.ProductoId == id);
        if (tienePedidos)
        {
            producto.Disponible = false;
            await _contexto.SaveChangesAsync();
            return Ok(new
            {
                eliminado = false,
                disponible = false,
                mensaje = "El producto tiene pedidos asociados y no se eliminó; se marcó como no disponible."
            });
        }

        _contexto.Productos.Remove(producto);
        await _contexto.SaveChangesAsync();

        return Ok(new
        {
            eliminado = true,
            mensaje = "Producto eliminado correctamente."
        });
    }

    private static ProductoDto ConvertirADto(Producto producto)
    {
        var extrasDto = new List<ExtraDto>();
        foreach (var extra in producto.Extras.OrderBy(e => e.Id))
        {
            extrasDto.Add(new ExtraDto
            {
                Id = extra.Id,
                Nombre = extra.Nombre,
                PrecioAdicional = extra.PrecioAdicional
            });
        }

        return new ProductoDto
        {
            Id = producto.Id,
            Nombre = producto.Nombre,
            Etiqueta = producto.Etiqueta,
            DescripcionCorta = producto.DescripcionCorta,
            DescripcionLarga = producto.DescripcionLarga,
            DatoDulce = producto.DatoDulce,
            Alergenos = producto.Alergenos,
            Precio = producto.Precio,
            ImagenUrl = producto.ImagenUrl,
            Disponible = producto.Disponible,
            Destacado = producto.Destacado,
            CategoriaId = producto.CategoriaId,
            CategoriaNombre = producto.Categoria?.Nombre ?? string.Empty,
            Extras = extrasDto
        };
    }
}
