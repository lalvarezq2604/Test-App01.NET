using FluentValidation;

namespace App01.Application.Validators;

public class RoleSearchValidator : AbstractValidator<Query.RoleSearch>
{
    public RoleSearchValidator()
    {
        RuleFor(x => x.PageSize)
            .GreaterThan(0).WithMessage("El campo PageSize es requerido.");

        RuleFor(x => x.PageNumber)
            .GreaterThan(0).WithMessage("El campo PageNumber es requerido.");
    }
}