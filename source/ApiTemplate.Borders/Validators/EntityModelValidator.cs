using ApiTemplate.Borders.Models;
using FluentValidation;
using FluentValidation.Results;

namespace ApiTemplate.Borders.Validators;

public abstract class EntityModelValidator<T> : AbstractValidator<T> where T : IEntityModel
{
    private const string CREATE = "Create";
    private const string UPDATE = "Update";

    public EntityModelValidator()
    {
        this.RuleSet(CREATE, this.RuleSetForCreate);
        this.RuleSet(UPDATE, this.RuleSetForUpdate);
    }

    public ValidationResult ValidateForCreate(T instance) =>
        this.Validate(instance, x => x.IncludeRuleSets(CREATE));

    public ValidationResult ValidateForUpdate(T instance) =>
        this.Validate(instance, x => x.IncludeRuleSets(UPDATE));

    protected abstract void RuleSetForCreate();
    protected abstract void RuleSetForUpdate();
}
