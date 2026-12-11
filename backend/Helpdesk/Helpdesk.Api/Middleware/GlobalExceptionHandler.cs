using Helpdesk.Application.Exceptions;
using Helpdesk.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Helpdesk.Api.Middleware;

/// <summary>
/// Middleware global de errores (IExceptionHandler, activado con UseExceptionHandler).
/// Traduce las excepciones a respuestas ProblemDetails (RFC 7807) con formato consistente:
/// <list type="bullet">
/// <item>DomainValidationException: 400</item>
/// <item>UnauthenticatedException: 401</item>
/// <item>NotFoundException: 404</item>
/// <item>DomainException (transición inválida, ticket cerrado): 409</item>
/// <item>Cualquier otra excepción: 500 con mensaje genérico, sin exponer detalles internos</item>
/// </list>
/// </summary>
public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(IProblemDetailsService problemDetailsService, ILogger<GlobalExceptionHandler> logger)
    {
        _problemDetailsService = problemDetailsService;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var problem = CreateProblem(exception);

        if (problem.Status >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "Error no controlado en {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);
        }
        else
        {
            _logger.LogWarning(
                "Petición rechazada con {StatusCode} en {Method} {Path}: {Reason}",
                problem.Status, httpContext.Request.Method, httpContext.Request.Path, exception.Message);
        }

        httpContext.Response.StatusCode = problem.Status.GetValueOrDefault(StatusCodes.Status500InternalServerError);

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception
        });
    }

    private static ProblemDetails CreateProblem(Exception exception)
    {
        if (exception is DomainValidationException validationException)
        {
            var errors = new Dictionary<string, string[]>();
            errors.Add(validationException.Field, new[] { validationException.Message });

            return new ValidationProblemDetails(errors)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Uno o más datos no son válidos."
            };
        }

        if (exception is NotFoundException)
        {
            return CreateProblem(StatusCodes.Status404NotFound, "Recurso no encontrado", exception.Message);
        }

        if (exception is DomainException)
        {
            return CreateProblem(StatusCodes.Status409Conflict, "Conflicto con el estado actual", exception.Message);
        }

        if (exception is UnauthenticatedException)
        {
            return CreateProblem(StatusCodes.Status401Unauthorized, "No autenticado", exception.Message);
        }

        if (exception is BadHttpRequestException badRequestException)
        {
            return CreateProblem(badRequestException.StatusCode, "Petición inválida", exception.Message);
        }

        return CreateProblem(
            StatusCodes.Status500InternalServerError,
            "Error inesperado",
            "Ocurrió un error inesperado. Inténtalo de nuevo más tarde.");
    }

    private static ProblemDetails CreateProblem(int status, string title, string detail)
    {
        return new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail
        };
    }
}
