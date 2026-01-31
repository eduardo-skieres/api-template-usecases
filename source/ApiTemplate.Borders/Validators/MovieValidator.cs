using ApiTemplate.Borders.Models;
using ApiTemplate.Borders.Resources;
using FluentValidation;

namespace ApiTemplate.Borders.Validators;

public class MovieValidator(Localizer localizer) : EntityModelValidator<MovieModel>
{
    protected override void RuleSetForCreate()
    {
        this.RuleFor(x => x.Title)
            .MinimumLength(1)
            .MaximumLength(100)
            .WithMessage(localizer.LengthMustBeInRange(1, 100))
            .NotNull()
            .WithMessage(localizer.RequiredField);

        this.RuleFor(x => x.ReleaseYear)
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
