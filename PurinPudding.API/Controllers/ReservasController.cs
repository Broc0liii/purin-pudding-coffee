using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PurinPudding.API.Data;
using PurinPudding.API.DTOs;
using PurinPudding.API.Models;

namespace PurinPudding.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservasController : ControllerBase
{
    private readonly AppDbContext _contexto;

    public ReservasController(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    [Authorize]
    [HttpGet]
    public async Task<ActionResult<List<ReservaDto>>> GetReservas()
    {
        var reservas = await _contexto.Reservas
            .AsNoTracking()
            .OrderBy(r => r.Fecha)
            .ThenBy(r => r.Hora)
            .ToListAsync();

        var resultado = new List<ReservaDto>();
        foreach (var reserva in reservas)
        {
            resultado.Add(ConvertirADto(reserva));
        }

        return Ok(resultado);
    }

    [HttpPost]
    public async Task<ActionResult<ReservaCreadaDto>> CrearReserva([FromBody] CrearReservaDto dto)
    {
        if (dto.Fecha < DateOnly.FromDateTime(DateTime.Today))
        {
            return BadRequest(new { mensaje = "La fecha de la reserva no puede ser anterior a hoy." });
        }

        var reserva = new Reserva
        {
            Nombre = dto.Nombre.Trim(),
            Correo = dto.Correo.Trim(),
            Fecha = dto.Fecha,
            Hora = dto.Hora.Trim(),
            NumeroPersonas = dto.NumeroPersonas,
            Notas = string.IsNullOrWhiteSpace(dto.Notas) ? null : dto.Notas.Trim(),
            Estado = "Pendiente",
            FechaCreacion = DateTime.Now
        };

        _contexto.Reservas.Add(reserva);
        await _contexto.SaveChangesAsync();

        var respuesta = new ReservaCreadaDto
        {
            Mensaje = "Tu solicitud de reserva fue recibida. Te confirmaremos pronto por correo.",
            Reserva = ConvertirADto(reserva)
        };

        return StatusCode(StatusCodes.Status201Created, respuesta);
    }

    [Authorize]
    [HttpPatch("{id:int}/estado")]
    public async Task<ActionResult<ReservaDto>> ActualizarEstado(int id, [FromBody] ActualizarEstadoReservaDto dto)
    {
        var estado = NormalizarEstadoReserva(dto.Estado);
        if (estado is null)
        {
            return BadRequest(new { mensaje = "Estado inválido. Usa 'Confirmada' o 'Cancelada'." });
        }

        var reserva = await _contexto.Reservas.FindAsync(id);
        if (reserva is null)
        {
            return NotFound(new { mensaje = "Reserva no encontrada." });
        }

        reserva.Estado = estado;
        await _contexto.SaveChangesAsync();

        return Ok(ConvertirADto(reserva));
    }

    private static string? NormalizarEstadoReserva(string valor)
    {
        var limpio = valor.Trim();
        if (limpio.Equals("Confirmada", StringComparison.OrdinalIgnoreCase))
            return "Confirmada";
        if (limpio.Equals("Cancelada", StringComparison.OrdinalIgnoreCase))
            return "Cancelada";
        return null;
    }

    private static ReservaDto ConvertirADto(Reserva reserva) => new()
    {
        Id = reserva.Id,
        Nombre = reserva.Nombre,
        Correo = reserva.Correo,
        Fecha = reserva.Fecha,
        Hora = reserva.Hora,
        NumeroPersonas = reserva.NumeroPersonas,
        Notas = reserva.Notas,
        Estado = reserva.Estado,
        FechaCreacion = reserva.FechaCreacion
    };
}
