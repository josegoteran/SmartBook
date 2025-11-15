using FluentValidation;
using SmartBook.Application.DTOs.Clientes;
using SmartBook.Application.Utils;

namespace SmartBook.Application.Validators.Clientes
{
    public class CreateClienteValidator : AbstractValidator<CreateClienteDto>
    {
        public CreateClienteValidator()
        {
            RuleFor(x => x.Identificacion)
                .NotEmpty().WithMessage("La identificación es obligatoria.");

            RuleFor(x => x.Nombres)
                .NotEmpty().WithMessage("El nombre es obligatorio.")
                .Must(n => n == StringSanitizer.WithoutDiacritics(n))
                .WithMessage("El nombre no debe tener acentos.");

            RuleFor(x => x.Email)
                .NotEmpty().EmailAddress()
                .WithMessage("Correo electrónico no válido.");

            RuleFor(x => x.Celular)
                .Matches(@"^\d{10}$")
                .WithMessage("El celular debe tener exactamente 10 dígitos.");

            RuleFor(x => x.FechaNacimiento)
                .Must(fn => fn.AddYears(14) <= DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage("El cliente debe ser mayor de 14 años.");
        }
    }
}
