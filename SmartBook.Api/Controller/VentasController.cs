using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartBook.Application.DTOs.Ventas;
using SmartBook.Domain.Entities;
using SmartBook.Infrastructure.Email;
using SmartBook.Infrastructure.PDF;
using SmartBook.Infrastructure.Persistence;

namespace SmartBook.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Vendedor")]
    public class VentasController : ControllerBase
    {
        private readonly SmartBookDbContext _db;
        private readonly PdfGenerator _pdf;
        private readonly EmailService _email;

        public VentasController(
            SmartBookDbContext db,
            PdfGenerator pdf,
            EmailService email)
        {
            _db = db;
            _pdf = pdf;
            _email = email;
        }


        private async Task<string> GenerarNumeroReciboAsync()
        {
            int count = await _db.Ventas.CountAsync();
            int next = count + 1;

            // FAC-2025-000001
            return $"FAC-{DateTime.UtcNow.Year}-{next.ToString("D6")}";
        }


        [HttpPost]
        public async Task<IActionResult> CrearVenta(CreateVentaDto dto)
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;

            if (userIdClaim == null)
                return Unauthorized(new { mensaje = "El token no contiene el ID del usuario." });

            int userId = int.Parse(userIdClaim);

            var usuario = await _db.Usuarios.FindAsync(userId);
            if (usuario is null)
                return Unauthorized(new { mensaje = "Usuario no válido." });

            var cliente = await _db.Clientes.FindAsync(dto.ClienteId);
            if (cliente is null)
                return BadRequest(new { mensaje = "Cliente no existe." });

            if (dto.Items.Count == 0)
                return BadRequest(new { mensaje = "Debe incluir al menos un libro." });

            foreach (var item in dto.Items)
            {
                var lote = await _db.Lotes.FirstOrDefaultAsync(
                    l => l.Id == item.LoteId && l.LibroId == item.LibroId);

                if (lote is null)
                    return BadRequest(new { mensaje = $"El lote {item.LoteId} no pertenece al libro {item.LibroId}." });

                if (item.Cantidad <= 0)
                    return BadRequest(new { mensaje = "Cantidad no puede ser negativa ni cero." });

                if (lote.StockDisponible < item.Cantidad)
                    return BadRequest(new { mensaje = $"Stock insuficiente en el lote {lote.Codigo}." });
            }

            var venta = new Venta
            {
                NumeroRecibo = await GenerarNumeroReciboAsync(),
                ClienteId = dto.ClienteId,
                UsuarioId = usuario.Id,
                Observaciones = dto.Observaciones,
                Fecha = DateTime.UtcNow
            };

            decimal total = 0;

            foreach (var item in dto.Items)
            {
                var lote = await _db.Lotes.FirstAsync(l => l.Id == item.LoteId);

                var ingreso = await _db.Ingresos
                    .Where(i => i.LoteId == item.LoteId)
                    .OrderByDescending(i => i.Fecha)
                    .FirstOrDefaultAsync();

                if (ingreso is null)
                    return BadRequest(new { mensaje = $"No existe ingreso para el lote {lote.Codigo}." });

                var precio = ingreso.ValorVentaPublico;
                total += precio * item.Cantidad;

                venta.Items.Add(new VentaItem
                {
                    LibroId = item.LibroId,
                    LoteId = item.LoteId,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = precio
                });

                lote.StockDisponible -= item.Cantidad;
            }

            venta.Total = total;

            _db.Ventas.Add(venta);
            await _db.SaveChangesAsync();


            var ventaCompleta = await _db.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Items).ThenInclude(i => i.Libro)
                .Include(v => v.Items).ThenInclude(i => i.Lote)
                .FirstAsync(v => v.Id == venta.Id);

            var pdfBytes = _pdf.GenerarFacturaPdf(ventaCompleta);

            var asuntoCorreo = $"Factura de Compra - {ventaCompleta.NumeroRecibo} - SmartBook Education";
            var cuerpoCorreo = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <style>
        body {{
            font-family: Arial, sans-serif;
            margin: 0;
            padding: 0;
            background-color: #ffffff;
        }}
        .header {{
            background: #076b32;
            color: white;
            padding: 40px 20px;
            text-align: center;
        }}
        .logo {{
            max-width: 120px;
        }}
        .content {{
            padding: 40px 30px;
            text-align: center;
        }}
        .footer {{
            padding: 30px 20px;
            text-align: center;
            font-size: 12px;
            color: #666666;
            border-top: 1px solid #e0e0e0;
        }}
    </style>
</head>
<body>
    <div class='header'>
        <img src='https://cecar.edu.co/images/logow.png' alt='SmartBook Education' class='logo'>
        <h1>SMARTBOOK EDUCATION</h1>
    </div>
    
    <div class='content'>
        <h2 style='color: #076b32;'>¡Gracias por su compra!</h2>
        <p>Su factura se encuentra adjunta a este correo.</p>
    </div>
    
    <div class='footer'>
        <p><strong>SmartBook Education System</strong></p>
        <p>contacto@smartbook.edu.co | www.smartbook.edu.co</p>
    </div>
</body>
</html>";

            await _email.SendEmailWithAttachmentAsync(
                cliente.Email,
                asuntoCorreo,
                cuerpoCorreo,
                pdfBytes,
                $"Factura_{ventaCompleta.NumeroRecibo}.pdf"
            );

            return CreatedAtAction(nameof(GetById), new { id = venta.Id },
                new { venta.Id, venta.NumeroRecibo, venta.Total });
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var venta = await _db.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Usuario)
                .Include(v => v.Items).ThenInclude(i => i.Libro)
                .Include(v => v.Items).ThenInclude(i => i.Lote)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (venta is null)
                return NotFound(new { mensaje = "Venta no encontrada." });

            return Ok(venta);
        }


        [HttpGet]
        public async Task<IActionResult> Buscar(
            DateTime? desde,
            DateTime? hasta,
            string? cliente,
            int? libro)
        {
            var q = _db.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Items)
                .AsQueryable();

            if (desde.HasValue)
                q = q.Where(v => v.Fecha >= desde.Value);

            if (hasta.HasValue)
                q = q.Where(v => v.Fecha <= hasta.Value);

            if (!string.IsNullOrWhiteSpace(cliente))
                q = q.Where(v => v.Cliente.Identificacion.Contains(cliente));

            if (libro.HasValue)
                q = q.Where(v => v.Items.Any(i => i.LibroId == libro));

            return Ok(await q.ToListAsync());
        }
    }
}
