using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PurinPudding.API.Data;
using PurinPudding.API.DTOs;
using PurinPudding.API.Models;

namespace PurinPudding.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidosController : ControllerBase
{
    private readonly AppDbContext _contexto;

    public PedidosController(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    [Authorize]
    [HttpGet]
    public async Task<ActionResult<List<PedidoDto>>> GetPedidos()
    {
        var pedidos = await _contexto.Pedidos
            .AsNoTracking()
            .Include(p => p.Detalles)
            .OrderByDescending(p => p.FechaCreacion)
            .ThenByDescending(p => p.Id)
            .ToListAsync();

        var resultado = new List<PedidoDto>();
        foreach (var pedido in pedidos)
        {
            resultado.Add(ConvertirADto(pedido));
        }

        return Ok(resultado);
    }

    [HttpPost]
    public async Task<ActionResult<PedidoDto>> CrearPedido([FromBody] CrearPedidoDto dto)
    {
        if (dto.Items.Count == 0)
        {
            return BadRequest(new { mensaje = "El carrito no puede estar vacío." });
        }

        var tipoRecogida = NormalizarTipoRecogida(dto.TipoRecogida);
        if (tipoRecogida is null)
        {
            return BadRequest(new { mensaje = "Tipo de recogida inválido. Usa 'Lo antes posible' o 'Elegir una hora'." });
        }

        string? horaRecogida = null;
        if (tipoRecogida == "Elegir una hora")
        {
            if (string.IsNullOrWhiteSpace(dto.HoraRecogida))
            {
                return BadRequest(new { mensaje = "Debes elegir una hora de recogida." });
            }

            horaRecogida = dto.HoraRecogida.Trim();
        }

        var metodoPago = NormalizarMetodoPago(dto.MetodoPago);
        if (metodoPago is null)
        {
            return BadRequest(new { mensaje = "Método de pago inválido. Usa 'Tarjeta' o 'Pagar al recoger'." });
        }

        var idsProductos = new List<int>();
        foreach (var item in dto.Items)
        {
            if (!idsProductos.Contains(item.ProductoId))
            {
                idsProductos.Add(item.ProductoId);
            }
        }

        var productos = await _contexto.Productos
            .Include(p => p.Extras)
            .Where(p => idsProductos.Contains(p.Id))
            .ToListAsync();

        var detalles = new List<PedidoDetalle>();
        var total = 0m;

        foreach (var item in dto.Items)
        {
            var producto = productos.FirstOrDefault(p => p.Id == item.ProductoId);
            if (producto is null)
            {
                return BadRequest(new { mensaje = $"El producto con Id {item.ProductoId} no existe." });
            }

            if (!producto.Disponible)
            {
                return BadRequest(new { mensaje = $"El producto '{producto.Nombre}' no está disponible por el momento." });
            }

            ExtraProducto? extra = null;
            if (item.ExtraId.HasValue)
            {
                extra = producto.Extras.FirstOrDefault(e => e.Id == item.ExtraId.Value);
                if (extra is null)
                {
                    return BadRequest(new { mensaje = $"El extra seleccionado no pertenece a '{producto.Nombre}'." });
                }
            }

            var precioUnitario = producto.Precio + (extra?.PrecioAdicional ?? 0m);
            var subtotal = precioUnitario * item.Cantidad;
            total += subtotal;

            detalles.Add(new PedidoDetalle
            {
                ProductoId = producto.Id,
                NombreProducto = producto.Nombre,
                ExtraSeleccionado = extra?.Nombre,
                PrecioUnitario = precioUnitario,
                Cantidad = item.Cantidad,
                Subtotal = subtotal
            });
        }

        var ultimoId = await _contexto.Pedidos.MaxAsync(p => (int?)p.Id) ?? 0;
        var folio = $"PP-{ultimoId + 101:D4}";

        var pedido = new Pedido
        {
            Folio = folio,
            NombreCliente = dto.NombreCliente.Trim(),
            Telefono = dto.Telefono.Trim(),
            Correo = dto.Correo.Trim(),
            TipoRecogida = tipoRecogida,
            HoraRecogida = horaRecogida,
            MetodoPago = metodoPago,
            Estado = "Confirmado",
            Total = total,
            FechaCreacion = DateTime.Now,
            Detalles = detalles
        };

        _contexto.Pedidos.Add(pedido);
        await _contexto.SaveChangesAsync();

        return CreatedAtAction(nameof(GetPedidoPorFolio), new { folio = pedido.Folio }, ConvertirADto(pedido));
    }

    [HttpGet("{folio}")]
    public async Task<ActionResult<PedidoDto>> GetPedidoPorFolio(string folio)
    {
        var folioNormalizado = folio.Trim().ToUpperInvariant();

        var pedido = await _contexto.Pedidos
            .AsNoTracking()
            .Include(p => p.Detalles)
            .FirstOrDefaultAsync(p => p.Folio == folioNormalizado);

        if (pedido is null)
        {
            return NotFound(new { mensaje = "Pedido no encontrado." });
        }

        return Ok(ConvertirADto(pedido));
    }

    [Authorize]
    [HttpPatch("{id:int}/estado")]
    public async Task<ActionResult<PedidoDto>> ActualizarEstado(int id, [FromBody] ActualizarEstadoPedidoDto dto)
    {
        var estado = NormalizarEstadoPedido(dto.Estado);
        if (estado is null)
        {
            return BadRequest(new { mensaje = "Estado inválido. Usa 'Confirmado', 'En preparación' o 'Listo'." });
        }

        var pedido = await _contexto.Pedidos
            .Include(p => p.Detalles)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pedido is null)
        {
            return NotFound(new { mensaje = "Pedido no encontrado." });
        }

        pedido.Estado = estado;
        await _contexto.SaveChangesAsync();

        return Ok(ConvertirADto(pedido));
    }

    private static string? NormalizarTipoRecogida(string valor)
    {
        var limpio = valor.Trim();
        if (limpio.Equals("Lo antes posible", StringComparison.OrdinalIgnoreCase))
            return "Lo antes posible";
        if (limpio.Equals("Elegir una hora", StringComparison.OrdinalIgnoreCase))
            return "Elegir una hora";
        return null;
    }

    private static string? NormalizarMetodoPago(string valor)
    {
        var limpio = valor.Trim();
        if (limpio.Equals("Tarjeta", StringComparison.OrdinalIgnoreCase))
            return "Tarjeta";
        if (limpio.Equals("Pagar al recoger", StringComparison.OrdinalIgnoreCase))
            return "Pagar al recoger";
        return null;
    }

    private static string? NormalizarEstadoPedido(string valor)
    {
        var limpio = valor.Trim();
        if (limpio.Equals("Confirmado", StringComparison.OrdinalIgnoreCase))
            return "Confirmado";
        if (limpio.Equals("En preparación", StringComparison.OrdinalIgnoreCase)
            || limpio.Equals("En preparacion", StringComparison.OrdinalIgnoreCase))
            return "En preparación";
        if (limpio.Equals("Listo", StringComparison.OrdinalIgnoreCase))
            return "Listo";
        return null;
    }

    private static PedidoDto ConvertirADto(Pedido pedido)
    {
        var detallesDto = new List<PedidoDetalleDto>();
        foreach (var detalle in pedido.Detalles.OrderBy(d => d.Id))
        {
            detallesDto.Add(new PedidoDetalleDto
            {
                ProductoId = detalle.ProductoId,
                NombreProducto = detalle.NombreProducto,
                ExtraSeleccionado = detalle.ExtraSeleccionado,
                PrecioUnitario = detalle.PrecioUnitario,
                Cantidad = detalle.Cantidad,
                Subtotal = detalle.Subtotal
            });
        }

        return new PedidoDto
        {
            Id = pedido.Id,
            Folio = pedido.Folio,
            NombreCliente = pedido.NombreCliente,
            Telefono = pedido.Telefono,
            Correo = pedido.Correo,
            TipoRecogida = pedido.TipoRecogida,
            HoraRecogida = pedido.HoraRecogida,
            MetodoPago = pedido.MetodoPago,
            Estado = pedido.Estado,
            Total = pedido.Total,
            FechaCreacion = pedido.FechaCreacion,
            Detalles = detallesDto
        };
    }
}
