using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace RentARide.API.Common;

public static class ValidationExtensions
{
    public static async Task<ActionResult?> ValidateAsync<T>(this IValidator<T> validator, T model, ControllerBase controller, CancellationToken cancellationToken = default)
    {
        var result = await validator.ValidateAsync(model, cancellationToken);
        if (result.IsValid) return null;
        var errors = result.Errors.Select(e => e.ErrorMessage).ToList();
        return controller.BadRequest(ApiResponse<object>.Fail("Validation failed.", errors));
    }
}
