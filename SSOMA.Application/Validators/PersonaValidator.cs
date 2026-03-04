using FluentValidation;
using SSOMA.Application.DTOs;

namespace SSOMA.Application.Validators;

public class CreatePersonaValidator : AbstractValidator<CreatePersonaDto>
{
    public CreatePersonaValidator()
    {
        RuleFor(x => x.Nombres).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Apellidos).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Dni).NotEmpty().Length(8).Matches(@"^\d{8}$").WithMessage("El DNI debe tener 8 dígitos numéricos");
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
        RuleFor(x => x.Telefono).MaximumLength(20).When(x => x.Telefono != null);
        RuleFor(x => x.Cargo).MaximumLength(100).When(x => x.Cargo != null);
    }
}

public class UpdatePersonaValidator : AbstractValidator<UpdatePersonaDto>
{
    public UpdatePersonaValidator()
    {
        RuleFor(x => x.Nombres).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Apellidos).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Dni).NotEmpty().Length(8).Matches(@"^\d{8}$");
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
    }
}
