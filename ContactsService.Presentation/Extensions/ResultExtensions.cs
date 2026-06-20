using ContactsService.Application.Localization;
using ContactsService.Domain.Abstractions;
using ContactsService.Presentation.Models;
using Microsoft.AspNetCore.Mvc;

namespace ContactsService.Presentation.Extensions;

public static class ResultExtensions
{
    public static IActionResult ToActionResult<T>(this Result<T> result) =>
        result.IsSuccess
            ? new OkObjectResult(ApiResponse<T>.Ok(result.Value))
            : ErrorResult<T>(result.Error);

    public static IActionResult ToActionResult(this Result result) =>
        result.IsSuccess
            ? new OkObjectResult(ApiResponse<object>.Ok(null))
            : ErrorResult<object>(result.Error);

    private static ObjectResult ErrorResult<T>(Error error)
    {
        var message = FaExceptionMessage.Resolve(error);
        var errors = message.Split(" | ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        return new ObjectResult(ApiResponse<T>.Fail(message, errors)) { StatusCode = StatusFor(error.Code) };
    }

    private static int StatusFor(string code) => code switch
    {
        ErrorCodes.Contact.NotFound => StatusCodes.Status404NotFound,
        ErrorCodes.Contact.AlreadyExists => StatusCodes.Status409Conflict,
        _ => StatusCodes.Status400BadRequest,
    };
}