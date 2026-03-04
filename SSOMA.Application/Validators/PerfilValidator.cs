using FluentValidation;
using SSOMA.Application.DTOs;

namespace SSOMA.Application.Validators;

public class CreatePerfilValidator : AbstractValidator<CreatePerfilDto>
{
    public CreatePerfilValidator()
    {
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Descripcion).MaximumLength(200).When(x => x.Descripcion != null);
    }
}
