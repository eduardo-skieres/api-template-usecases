using ApiTemplate.Borders.Shared;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ApiTemplate.Api.Controllers;

public abstract class BaseController : Controller
{
    protected ActionResult ResolveExeception(Exception exception)
    {
        if (exception is ValidationException validationException)
        {
            var errors = validationException.Errors
                .GroupBy(static x => x.PropertyName)
                .ToDictionary(static key => key.Key, static value => value.Select(static x => x.ErrorMessage).ToArray());

            var error = new ValidationProblemDetails(errors);

            return this.BadRequest(error);
        }
        else
        {
            throw exception;
        }
    }

    protected ActionResult Resolve(Result result) =>
        result.IsSuccess ? this.Ok() : this.ResolveExeception(result.Exception);

    protected ActionResult<T> Resolve<T>(Result<T> result) =>
        result.IsSuccess ? this.Ok(result.Value) : this.ResolveExeception(result.Exception);
}
