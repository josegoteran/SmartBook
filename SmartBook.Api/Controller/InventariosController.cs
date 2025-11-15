using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartBook.Application.DTOs.Inventario;
using SmartBook.Infrastructure.Persistence;

namespace SmartBook.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Vendedor")]
    public class InventariosController : ControllerBase
    {
        private readonly SmartBookDbContext _db;

        public InventariosController(SmartBookDbContext db)
        {
            _db = db;
        }

        [HttpGet("{loteId}")]
        public async Task<IActionResult> GetInventario(int loteId)
        {
            var lote = await _db.Lotes
                .Include(l => l.Libro)
                .FirstOrDefaultAsync(l => l.Id == loteId);

            if (lote is null)
                return NotFound(new { mensaje = "Lote no encontrado." });

            var cantidadComprada = await _db.Ingresos
                .Where(i => i.LoteId == loteId)
                .SumAsync(i => i.Unidades);

            var cantidadVendida = await _db.VentaItems
                .Where(v => v.LoteId == loteId)
                .SumAsync(v => v.Cantidad);

            var inventario = new InventarioDto
            {
                Nivel = lote.Libro.Nivel,
                NombreLibro = lote.Libro.Nombre,
                CantidadComprada = cantidadComprada,
                CantidadVendida = cantidadVendida,
                CantidadFisico = lote.StockDisponible,
                LoteCodigo = lote.Codigo
            };

            return Ok(inventario);
        }
    }
}
