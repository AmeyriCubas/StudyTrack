using Microsoft.AspNetCore.Mvc;
using StudyTrack.Application.Common;

namespace StudyTrack.API.Extensions;

public static class ResultExtensions
{
    public static ActionResult<T> ToActionResult<T>(
        this Result<T> result,
        ControllerBase controller,
        int successStatusCode = StatusCodes.Status200OK)
    {
        if (result.IsSuccess)
        {
            return controller.StatusCode(successStatusCode, result.Value);
        }

        return MapFailure(result, controller);
    }

    public static IActionResult ToNoContentResult(
        this Result result,
        ControllerBase controller)
    {
        return result.IsSuccess
            ? controller.NoContent()
            : MapFailure(result, controller);
    }

    private static ObjectResult MapFailure(Result result, ControllerBase controller)
    {
        var statusCode = result.ErrorType switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status400BadRequest
        };

        return controller.Problem(
            detail: result.ErrorMessage,
            statusCode: statusCode);
    }
}
