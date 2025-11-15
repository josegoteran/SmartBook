using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartBook.Domain.Entities;
using SmartBook.Infrastructure.Persistence;
using SmartBook.Application.DTOs.Clientes;
using SmartBook.Application.Utils;

namespace SmartBook.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Usuario")] 
    public class ClientesController : ControllerBase
    {
        private readonly SmartBookDbContext _db;

        public ClientesController(SmartBookDbContext db) => _db = db;

        [HttpPost]
        public async Task<IActionResult> Create(CreateClienteDto dto)
        {
            if (await _db.Clientes.AnyAsync(c => c.Identificacion == dto.Identificacion))
                return UnprocessableEntity(new { message = "Identificación ya registrada" });

            if (await _db.Clientes.AnyAsync(c => c.Email == dto.Email))
                return UnprocessableEntity(new { message = "Email ya registrado" });

            if (await _db.Clientes.AnyAsync(c => c.Celular == dto.Celular))
                return UnprocessableEntity(new { message = "Celular ya registrado" });

            var entity = new Cliente
            {
                Identificacion = dto.Identificacion,
                Nombres = StringSanitizer.WithoutDiacritics(dto.Nombres.Trim()),
                FechaNacimiento = dto.FechaNacimiento,
                Email = dto.Email.ToLowerInvariant(),
                Celular = dto.Celular
            };

            _db.Clientes.Add(entity);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetByIdent),
                new { identificacion = entity.Identificacion },
                new
                {
                    entity.Id,
                    entity.Identificacion,
                    entity.Nombres,
                    entity.Email,
                    entity.Celular
                });
        }

        [HttpGet("{identificacion}")]
        public async Task<IActionResult> GetByIdent(string identificacion)
        {
            var c = await _db.Clientes.FirstOrDefaultAsync(x => x.Identificacion == identificacion);
            return c is null ? NotFound(new { message = "Cliente no encontrado" }) : Ok(c);
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] string? nombres)
        {
            var q = _db.Clientes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(nombres))
                q = q.Where(c => c.Nombres.Contains(nombres));

            var items = await q
                .Select(c => new
                {
                    c.Id,
                    c.Identificacion,
                    c.Nombres,
                    c.Email,
                    c.Celular
                })
                .ToListAsync();

            return Ok(items);
        }


        [HttpPut("{identificacion}")]
        public async Task<IActionResult> Update(string identificacion, UpdateClienteDto dto)
        {
            var c = await _db.Clientes.FirstOrDefaultAsync(x => x.Identificacion == identificacion);
            if (c is null)
                return NotFound(new { message = "Cliente no encontrado" });


            c.Nombres = StringSanitizer.WithoutDiacritics(dto.Nombres.Trim());
            c.Email = dto.Email.ToLowerInvariant();
            c.Celular = dto.Celular;
            c.FechaNacimiento = dto.FechaNacimiento;
            c.FechaActualizacion = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            return Ok(new { message = "Cliente actualizado correctamente" });
        }
    }
}
