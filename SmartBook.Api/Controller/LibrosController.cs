using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartBook.Application.DTOs.Libros;
using SmartBook.Infrastructure.Persistence;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Enums;

// Alias para evitar conflicto entre Entity y Enum
using LibroEntity = SmartBook.Domain.Entities.Libro;
using TipoLibroEnum = SmartBook.Domain.Enums.TipoLibro;

namespace SmartBook.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Vendedor")]
    public class LibrosController : ControllerBase
    {
        private readonly SmartBookDbContext _db;
        public LibrosController(SmartBookDbContext db) => _db = db;


        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CreateLibroDto dto)
        {
            bool existe = await _db.Libros.AnyAsync(l =>
                l.Nombre == dto.Nombre &&
                l.Nivel == dto.Nivel &&
                l.Tipo == (TipoLibroEnum)dto.Tipo &&
                l.Edicion == dto.Edicion);

            if (existe)
                return Conflict(new { mensaje = "Ya existe un libro con los mismos datos." });

            var libro = new LibroEntity
            {
                Nombre = dto.Nombre.Trim(),
                Nivel = dto.Nivel.Trim(),
                Tipo = (TipoLibroEnum)dto.Tipo,
                Editorial = dto.Editorial.Trim(),
                Edicion = dto.Edicion.Trim()
            };

            _db.Libros.Add(libro);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(ObtenerPorId), new { id = libro.Id }, libro);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var libro = await _db.Libros.FindAsync(id);
            if (libro is null)
                return NotFound(new { mensaje = "Libro no encontrado." });

            return Ok(libro);
        }


        [HttpGet]
        public async Task<IActionResult> Buscar(
            [FromQuery] string? nombre,
            [FromQuery] string? nivel,
            [FromQuery] int? tipo,
            [FromQuery] string? editorial,
            [FromQuery] string? edicion)
        {
            var query = _db.Libros.AsQueryable();

            if (!string.IsNullOrWhiteSpace(nombre))
                query = query.Where(l => l.Nombre.Contains(nombre));

            if (!string.IsNullOrWhiteSpace(nivel))
                query = query.Where(l => l.Nivel.Contains(nivel));

            if (tipo.HasValue)
                query = query.Where(l => (int)l.Tipo == tipo.Value);

            if (!string.IsNullOrWhiteSpace(editorial))
                query = query.Where(l => l.Editorial.Contains(editorial));

            if (!string.IsNullOrWhiteSpace(edicion))
                query = query.Where(l => l.Edicion.Contains(edicion));

            var resultados = await query
                .Select(l => new
                {
                    l.Id,
                    l.Nombre,
                    l.Nivel,
                    Tipo = l.Tipo.ToString(),
                    l.Editorial,
                    l.Edicion
                })
                .ToListAsync();

            return Ok(resultados);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] UpdateLibroDto dto)
        {
            var libro = await _db.Libros.FindAsync(id);
            if (libro is null)
                return NotFound(new { mensaje = "Libro no encontrado." });

            bool duplicado = await _db.Libros.AnyAsync(l =>
                l.Id != id &&
                l.Nombre == dto.Nombre &&
                l.Nivel == dto.Nivel &&
                l.Tipo == (TipoLibroEnum)dto.Tipo &&
                l.Edicion == dto.Edicion);

            if (duplicado)
                return Conflict(new { mensaje = "Ya existe otro libro con los mismos datos." });

            libro.Nombre = dto.Nombre.Trim();
            libro.Nivel = dto.Nivel.Trim();
            libro.Tipo = (TipoLibroEnum)dto.Tipo;
            libro.Editorial = dto.Editorial.Trim();
            libro.Edicion = dto.Edicion.Trim();

            await _db.SaveChangesAsync();

            return Ok(new { mensaje = "Libro actualizado correctamente." });
        }


        [HttpGet("stock")]
        public async Task<IActionResult> VerStockPorLibro()
        {
            var stock = await _db.Lotes
                .Include(l => l.Libro)
                .GroupBy(l => new { l.Libro.Nombre, l.Libro.Nivel, l.Libro.Tipo })
                .Select(g => new
                {
                    Libro = g.Key.Nombre,
                    Nivel = g.Key.Nivel,
                    Tipo = g.Key.Tipo.ToString(),
                    StockTotal = g.Sum(l => l.StockDisponible)
                })
                .ToListAsync();

            return Ok(stock);
        }
    }
}
