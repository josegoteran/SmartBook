using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartBook.Application.DTOs.Ingresos;
using SmartBook.Infrastructure.Persistence;
using SmartBook.Infrastructure.Utils;
using SmartBook.Domain.Entities;

namespace SmartBook.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Vendedor")]
    public class IngresosController : ControllerBase
    {
        private readonly SmartBookDbContext _db;
        public IngresosController(SmartBookDbContext db) => _db = db;


        [HttpPost]
        public async Task<IActionResult> Registrar([FromBody] CreateIngresoDto dto)
        {
            if (dto.ValorCompra <= 0 || dto.ValorVentaPublico <= 0)
                return BadRequest(new { mensaje = "Los valores deben ser mayores que cero." });

            var libro = await _db.Libros.FindAsync(dto.LibroId);
            if (libro is null)
                return NotFound(new { mensaje = "Libro no encontrado." });

            string codigoLote = await LoteCodeGenerator.GenerateAsync(_db);

            var lote = new Lote
            {
                Codigo = codigoLote,
                LibroId = dto.LibroId,
                StockDisponible = dto.Unidades,      
                FechaIngreso = DateTime.UtcNow       
            };
            _db.Lotes.Add(lote);

            var ingreso = new Ingreso
            {
                Fecha = DateTime.UtcNow,
                Lote = lote,
                LibroId = dto.LibroId,
                Unidades = dto.Unidades,
                ValorCompra = dto.ValorCompra,
                ValorVentaPublico = dto.ValorVentaPublico
            };
            _db.Ingresos.Add(ingreso);

            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(ObtenerPorId), new { id = ingreso.Id }, new
            {
                ingreso.Id,
                ingreso.Fecha,
                CodigoLote = lote.Codigo,
                ingreso.Unidades,
                ingreso.ValorCompra,
                ingreso.ValorVentaPublico
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var ingreso = await _db.Ingresos
                .Include(i => i.Lote)
                .Include(i => i.Libro)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (ingreso is null)
                return NotFound(new { mensaje = "Ingreso no encontrado." });

            return Ok(new
            {
                ingreso.Id,
                ingreso.Fecha,
                CodigoLote = ingreso.Lote.Codigo,
                Libro = ingreso.Libro.Nombre,
                ingreso.Libro.Nivel,
                Tipo = ingreso.Libro.Tipo.ToString(),
                ingreso.Unidades,
                ingreso.ValorCompra,
                ingreso.ValorVentaPublico
            });
        }

        [HttpGet]
        public async Task<IActionResult> Buscar(
            [FromQuery] DateTime? desde,
            [FromQuery] DateTime? hasta,
            [FromQuery] string? lote)
        {
            var query = _db.Ingresos
                .Include(i => i.Lote)
                .Include(i => i.Libro)
                .AsQueryable();

            if (desde.HasValue)
                query = query.Where(i => i.Fecha >= desde.Value);

            if (hasta.HasValue)
                query = query.Where(i => i.Fecha <= hasta.Value);

            if (!string.IsNullOrWhiteSpace(lote))
                query = query.Where(i => i.Lote.Codigo.Contains(lote));

            var resultados = await query
                .OrderByDescending(i => i.Fecha)
                .Select(i => new
                {
                    i.Id,
                    i.Fecha,
                    CodigoLote = i.Lote.Codigo,
                    Libro = i.Libro.Nombre,
                    i.Unidades,
                    i.ValorCompra,
                    i.ValorVentaPublico
                })
                .ToListAsync();

            return Ok(resultados);
        }
    }
}
