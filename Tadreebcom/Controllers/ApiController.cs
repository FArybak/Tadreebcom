using ErrorOr;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Tadreebcom.Controllers
{
    [ApiController]
    [Produces("application/json")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public abstract class ApiController : ControllerBase
    {
        // 200 with the value, or the mapped error.
        protected IActionResult Respond<T>(ErrorOr<T> result) =>
            result.Match<IActionResult>(value => Ok(value), ErrorResult);

        // Custom success response (for example 201 Created).
        protected IActionResult Respond<T>(ErrorOr<T> result, Func<T, IActionResult> onSuccess) =>
            result.Match(onSuccess, ErrorResult);

        // 204 with no body, or the mapped error. For Updated, Deleted and Success results.
        protected IActionResult RespondNoContent<T>(ErrorOr<T> result) =>
            result.Match<IActionResult>(_ => NoContent(), ErrorResult);

        // CSV download, or the mapped error.
        protected IActionResult RespondFile(ErrorOr<CsvFile> result) =>
            result.Match<IActionResult>(file => File(file.Content, CsvFile.ContentType, file.FileName), ErrorResult);

        protected IActionResult ErrorResult(List<Error> errors)
        {
            if (errors.Count == 0) return Problem();

            // Only validation errors: one 400 with a field-by-field breakdown.
            if (errors.All(e => e.Type == ErrorType.Validation))
            {
                var modelState = new ModelStateDictionary();
                foreach (var error in errors)
                    modelState.AddModelError(error.Code, error.Description);

                return ValidationProblem(modelState);
            }

            // Anything else: the first error decides the status code.
            return SingleErrorResult(errors[0]);
        }

        private IActionResult SingleErrorResult(Error error)
        {
            var status = error.Type switch
            {
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status500InternalServerError
            };

            var problem = ProblemDetailsFactory.CreateProblemDetails(
                HttpContext, statusCode: status, detail: error.Description);

            // A stable machine-readable code, so the front end can react without parsing the message.
            problem.Extensions["code"] = error.Code;

            return new ObjectResult(problem) { StatusCode = status };
        }
    }
}