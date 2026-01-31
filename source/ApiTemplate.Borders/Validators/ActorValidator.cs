using ApiTemplate.Borders.Models;
using ApiTemplate.Borders.Resources;
using FluentValidation;

namespace ApiTemplate.Borders.Validators;

public class ActorValidator(Localizer localizer) : EntityModelValidator<ActorModel>
{
    protected override void RuleSetForCreate()
    {
        this.RuleFor(x => x.Name)
            .MinimumLength(1)
            .WithMessage(localizer.TheLengthMustBeAtLeastNCharacters(1))
            .MaximumLength(100)
            .NotNull()
            .WithMessage(localizer.RequiredField);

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

