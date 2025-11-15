using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartBook.Application.DTOs.Usuarios;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Enums;
using SmartBook.Infrastructure.Persistence;

namespace SmartBook.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsuariosController : ControllerBase
    {
        private readonly SmartBookDbContext _db;

        public UsuariosController(SmartBookDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> BuscarUsuarios([FromQuery] string? nombres, [FromQuery] int? rol)
        {
            var query = _db.Usuarios.AsQueryable();

            if (!string.IsNullOrWhiteSpace(nombres))
                query = query.Where(u => u.Nombres.Contains(nombres));

            if (rol.HasValue)
                query = query.Where(u => (int)u.Rol == rol);

            var usuarios = await query
                .Select(u => new
                {
                    u.Id,
                    u.Identificacion,
                    u.Nombres,
                    u.Email,
                    Rol = u.Rol.ToString(),
                    u.Activo
                })
                .ToListAsync();

            return Ok(usuarios);
        }


        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var usuario = await _db.Usuarios
                .Select(u => new
                {
                    u.Id,
                    u.Identificacion,
                    u.Nombres,
                    u.Email,
                    Rol = u.Rol.ToString(),
                    u.Activo
                })
                .FirstOrDefaultAsync(u => u.Id == id);

            if (usuario == null)
                return NotFound(new { mensaje = "Usuario no encontrado." });

            return Ok(usuario);
        }


        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")] 
        public async Task<IActionResult> ActualizarUsuario(int id, [FromBody] UpdateUsuarioDto dto)
        {
            var usuario = await _db.Usuarios.FindAsync(id);
            if (usuario is null)
                return NotFound(new { mensaje = "Usuario no encontrado." });

            if (!dto.Email.EndsWith("@cecar.edu.co"))
                return BadRequest(new { mensaje = "Solo se permiten correos institucionales (@cecar.edu.co)." });

            if (usuario.Rol == RolUsuario.Admin && User.IsInRole("Vendedor"))
                return Forbid();

            usuario.Nombres = dto.Nombres;
            usuario.Email = dto.Email.ToLowerInvariant();
            usuario.Rol = (RolUsuario)dto.Rol;
            usuario.Activo = dto.Activo;

            await _db.SaveChangesAsync();
            return Ok(new { mensaje = "Usuario actualizado correctamente." });
        }



        [HttpPatch("{id}/estado")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CambiarEstado(int id, [FromQuery] bool activo)
        {
            var usuario = await _db.Usuarios.FindAsync(id);
            if (usuario is null)
                return NotFound(new { mensaje = "Usuario no encontrado." });

            usuario.Activo = activo;
            await _db.SaveChangesAsync();

            var estado = activo ? "activado" : "inactivado";
            return Ok(new { mensaje = $"Usuario {estado} correctamente." });
        }
    }
}
