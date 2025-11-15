using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FluentValidation;
using SmartBook.Application.DTOs.Usuarios;
using System.Text.RegularExpressions;

namespace SmartBook.Application.Validators.Usuarios
{
    public class RegisterUsuarioValidator : AbstractValidator<RegisterUsuarioDto>
    {
        public RegisterUsuarioValidator()
        {
            RuleFor(x => x.Identificacion).NotEmpty();
            RuleFor(x => x.Nombres).NotEmpty();

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .Must(email => email.EndsWith("@cecar.edu.co"))
                .WithMessage("Solo se permiten correos institucionales (@cecar.edu.co).");

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(8)
                .WithMessage("La contraseña debe tener al menos 8 caracteres.");
        }
    }
}
