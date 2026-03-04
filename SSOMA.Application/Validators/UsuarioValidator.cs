using FluentValidation;
using SSOMA.Application.DTOs;

namespace SSOMA.Application.Validators;

public class CreateUsuarioValidator : AbstractValidator<CreateUsuarioDto>
{
    public CreateUsuarioValidator()
    {
        RuleFor(x => x.Username).NotEmpty().MinimumLength(3).MaximumLength(30)
            .Matches(@"^[a-zA-Z0-9._]+$").WithMessage("El username solo puede contener letras, números, puntos y guiones bajos");
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6).MaximumLength(100);
        RuleFor(x => x.PersonaId).GreaterThan(0);
        RuleFor(x => x.PerfilId).GreaterThan(0);
    }
}

public class UpdateUsuarioValidator : AbstractValidator<UpdateUsuarioDto>
{
    public UpdateUsuarioValidator()
    {
        RuleFor(x => x.Username).NotEmpty().MinimumLength(3).MaximumLength(30);
        RuleFor(x => x.Password).MinimumLength(6).When(x => !string.IsNullOrEmpty(x.Password));
        RuleFor(x => x.PersonaId).GreaterThan(0);
        RuleFor(x => x.PerfilId).GreaterThan(0);
    }
}

public class LoginValidator : AbstractValidator<LoginRequestDto>
{
    public LoginValidator()
    {
        RuleFor(x => x.Username).NotEmpty();
        RuleFor(x => x.Password).NotEmpty();
    }
}
