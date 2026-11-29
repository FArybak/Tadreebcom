using Application.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Tadreebcom.Errors
{
    // Handles exceptions that escape the services. Expected failures never get here: they are ErrorOr results.
    internal sealed class GlobalExceptionHandler(
        IProblemDetailsService problemDetailsService,
        ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            // The client closed the connection: nothing to send and nothing to log.
            if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
            {
                httpContext.Response.StatusCode = 499;
                return true;
            }

            int status;
            string title;
            string detail;
            string? code = null;

            if (exception is DbUpdateConcurrencyException)
            {
                // Two people changed the same internship at the same moment (the RowVersion check).
                logger.LogWarning(exception, "Concurrency conflict on {Method} {Path}",
                    httpContext.Request.Method, httpContext.Request.Path);

                status = StatusCodes.Status409Conflict;
                title = "Conflict";
                detail = CommonErrors.ConcurrencyConflict.Description;
                code = CommonErrors.ConcurrencyConflict.Code;
            }
            else if (exception is BadHttpRequestException badRequest)
            {
                // For example a body over the size limit or a malformed request.
                logger.LogWarning("Bad request on {Method} {Path}: {Message}",
                    httpContext.Request.Method, httpContext.Request.Path, badRequest.Message);

                status = badRequest.StatusCode;
                title = "Bad request";
                detail = "The request could not be processed.";
            }
            else
            {
                logger.LogError(exception, "Unhandled exception on {Method} {Path}",
                    httpContext.Request.Method, httpContext.Request.Path);

                status = StatusCodes.Status500InternalServerError;
                title = "An unexpected error occurred";
                detail = "Something went wrong on our side. Please try again later.";
            }

            var problem = new ProblemDetails { Status = status, Title = title, Detail = detail };
            if (code is not null) problem.Extensions["code"] = code;

            httpContext.Response.StatusCode = status;

            return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problem,
                Exception = exception
            });
        }
    }
}