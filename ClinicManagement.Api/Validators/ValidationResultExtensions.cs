using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ClinicManagement.Api.Validators;

public static class ValidationResultExtensions
{
    // Copies FluentValidation errors into a ModelStateDictionary, so ValidationProblem(...)
    // returns the same ProblemDetails shape (type, status, errors, traceId) as the automatic 400.
    public static ModelStateDictionary ToModelState(this ValidationResult result)
    {
        var modelState = new ModelStateDictionary();
        foreach (var error in result.Errors)
            modelState.AddModelError(error.PropertyName, error.ErrorMessage);
        return modelState;
    }
}
