using ApiTemplate.Borders.Models;
using ApiTemplate.Borders.Resources;
using FluentValidation;

namespace ApiTemplate.Borders.Validators;

public class DirectorValidator(Localizer localizer) : EntityModelValidator<DirectorModel>
{
    protected override void RuleSetForCreate()
    {
        this.RuleFor(x => x.Name)
            .NotNull()
            .WithMessage(localizer.RequiredField)
            .MinimumLength(1)
            .WithMessage(localizer.TheLengthMustBeAtLeastNCharacters(1))
            .MaximumLength(100)
            .WithMessage(localizer.TheLengthMustBeLessThanOrEqualToNCharacters(100));

        this.RuleFor(x => x.BirthYear)
            .NotEmpty()
            .WithMessage(localizer.RequiredField);
    }

    protected override void RuleSetForUpdate()
    {
        this.RuleSetForCreate();
        this.RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(localizer.RequiredField);
    }
}

