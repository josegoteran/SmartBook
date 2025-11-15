using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SmartBook.Domain.Enums;

namespace SmartBook.Domain.Entities
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Identificacion { get; set; } = default!;
        public string Nombres { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PasswordHash { get; set; } = default!;
        public RolUsuario Rol { get; set; }
        public bool Activo { get; set; } = true;

        public string? EmailVerificationToken { get; set; }
        public DateTime? EmailTokenExpiresAt { get; set; }

        public string? ResetToken { get; set; }
        public DateTime? ResetTokenExpiresAt { get; set; }


        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
