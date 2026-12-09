using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PurinPudding.API.Data;
using PurinPudding.API.DTOs;

namespace PurinPudding.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly AppDbContext _contexto;

    public CategoriasController(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    [HttpGet]
    public async Task<ActionResult<List<CategoriaDto>>> GetCategorias()
    {
        var categorias = await _contexto.Categorias
            .AsNoTracking()
            .OrderBy(c => c.Orden)
            .ToListAsync();

        var resultado = new List<CategoriaDto>();
        foreach (var categoria in categorias)
        {
            resultado.Add(new CategoriaDto
            {
                Id = categoria.Id,
                Nombre = categoria.Nombre,
                Orden = categoria.Orden
            });
        }

        return Ok(resultado);
    }
}
