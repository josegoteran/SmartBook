using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartBook.Infrastructure.Persistence;
using SmartBook.Infrastructure.Security;
using SmartBook.Infrastructure.Email;
using SmartBook.Application.DTOs.Usuarios;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Enums;

namespace SmartBook.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SeguridadController : ControllerBase
    {
        private readonly SmartBookDbContext _db;
        private readonly JwtTokenService _jwt;
        private readonly EmailService _email;

        public SeguridadController(SmartBookDbContext db, JwtTokenService jwt, EmailService email)
        {
            _db = db;
            _jwt = jwt;
            _email = email;
        }
        [HttpPost("registrar")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RegistrarUsuario(RegisterUsuarioDto dto)
        {
            if (await _db.Usuarios.AnyAsync(u => u.Email == dto.Email))
                return BadRequest(new { mensaje = "El correo ya está registrado." });

            var usuario = new Usuario
            {
                Identificacion = dto.Identificacion,
                Nombres = dto.Nombres,
                Email = dto.Email.ToLowerInvariant(),
                PasswordHash = PasswordHasher.HashPassword(dto.Password),
                Rol = (RolUsuario)dto.Rol,
                EmailVerificationToken = Guid.NewGuid().ToString("N"),
                EmailTokenExpiresAt = DateTime.UtcNow.AddHours(1),
                Activo = true
            };

            _db.Usuarios.Add(usuario);
            await _db.SaveChangesAsync();

            var enlaceVerificacion = $"https://localhost:7071/api/seguridad/verificar-correo?token={usuario.EmailVerificationToken}";
            await _email.SendEmailAsync(
                usuario.Email,
                "Verificación de correo - SmartBook",
                $"<p>Hola {usuario.Nombres},</p><p>Haz clic <a href='{enlaceVerificacion}'>aquí</a> para verificar tu cuenta.</p>"
            );

            return Ok(new { mensaje = "Usuario registrado. Revisa tu correo para verificar tu cuenta." });
        }


        [HttpGet("verificar-correo")]
        [AllowAnonymous]
        public async Task<IActionResult> VerificarCorreo([FromQuery] string token)
        {
            var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.EmailVerificationToken == token);
            if (usuario is null || usuario.EmailTokenExpiresAt < DateTime.UtcNow)
                return BadRequest(new { mensaje = "El token es inválido o ha expirado." });

            usuario.EmailVerificationToken = null;
            usuario.EmailTokenExpiresAt = null;
            usuario.Activo = true;
            await _db.SaveChangesAsync();

            return Ok(new { mensaje = "Correo verificado correctamente." });
        }


        [HttpPost("iniciar-sesion")]
        [AllowAnonymous]
        public async Task<IActionResult> IniciarSesion(LoginUsuarioDto dto)
        {
            var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Email == dto.Email.ToLowerInvariant());
            if (usuario is null || !PasswordHasher.VerifyPassword(dto.Password, usuario.PasswordHash))
                return Unauthorized(new { mensaje = "Credenciales inválidas." });

            if (!usuario.Activo)
                return Unauthorized(new { mensaje = "Cuenta inactiva o sin verificar." });

            var token = _jwt.GenerateToken(usuario.Id, usuario.Nombres, usuario.Rol.ToString());
            return Ok(new
            {
                token,
                usuario = new
                {
                    usuario.Id,
                    usuario.Nombres,
                    usuario.Email,
                    Rol = usuario.Rol.ToString()
                }
            });
        }


        [HttpPost("solicitar-restablecimiento")]
        [AllowAnonymous]
        public async Task<IActionResult> SolicitarRestablecimiento(RequestPasswordResetDto dto)
        {
            var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Email == dto.Email.ToLowerInvariant());
            if (usuario is null)
                return NotFound(new { mensaje = "No existe un usuario con ese correo." });

            usuario.ResetToken = Guid.NewGuid().ToString("N");
            usuario.ResetTokenExpiresAt = DateTime.UtcNow.AddHours(1);
            await _db.SaveChangesAsync();

            var enlace = $"https://localhost:7071/api/seguridad/restablecer-contrasena?token={usuario.ResetToken}";
            var html = $@"
                <h3>Recuperación de contraseña - SmartBook</h3>
                <p>Hola {usuario.Nombres},</p>
                <p>Has solicitado restablecer tu contraseña. Haz clic en el siguiente enlace:</p>
                <p><a href='{enlace}'>Restablecer contraseña</a></p>
                <p>Este enlace expirará en 1 hora.</p>
            ";

            await _email.SendEmailAsync(usuario.Email, "Recuperación de contraseña", html);

            return Ok(new { mensaje = "Se ha enviado un enlace de recuperación a tu correo." });
        }

        [HttpPost("restablecer-contrasena")]
        [AllowAnonymous]
        public async Task<IActionResult> RestablecerContrasena(ResetPasswordDto dto)
        {
            var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.ResetToken == dto.Token);
            if (usuario is null || usuario.ResetTokenExpiresAt < DateTime.UtcNow)
                return BadRequest(new { mensaje = "El token es inválido o ha expirado." });

            usuario.PasswordHash = PasswordHasher.HashPassword(dto.NewPassword);
            usuario.ResetToken = null;
            usuario.ResetTokenExpiresAt = null;
            await _db.SaveChangesAsync();

            return Ok(new { mensaje = "Contraseña restablecida correctamente." });
        }

        [HttpGet("perfil")]
        [Authorize]
        public async Task<IActionResult> Perfil()
        {
            var idClaim = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;

            if (string.IsNullOrEmpty(idClaim))
                return Unauthorized(new { mensaje = "Token inválido." });

            if (!int.TryParse(idClaim, out int userId))
                return BadRequest(new { mensaje = "ID de usuario inválido." });

            var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Id == userId);
            if (usuario is null)
                return NotFound(new { mensaje = "Usuario no encontrado." });

            return Ok(new
            {
                usuario.Id,
                usuario.Nombres,
                usuario.Email,
                Rol = usuario.Rol.ToString()
            });
        }

    }
}
