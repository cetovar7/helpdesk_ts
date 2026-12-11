using Helpdesk.Api.Filters;
using Helpdesk.Api.Middleware;

namespace Helpdesk.Api.Extensions;

/// <summary>Registra y activa el manejo global de errores de la API.</summary>
public static class ErrorHandlingExtensions
{
    /// <summary>
    /// Registra ProblemDetails, el middleware global de excepciones, la respuesta 400 de validación
    /// de modelo y los mensajes de binding en español. Reemplaza a AddControllers().
    /// </summary>
    public static IServiceCollection AddErrorHandling(this IServiceCollection services)
    {
        services.AddProblemDetails();
        services.AddExceptionHandler<GlobalExceptionHandler>();

        services.AddControllers(options =>
            {
                options.ModelBindingMessageProvider.UseSpanishMessages();
            })
            .ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = ValidationProblemResponseFactory.Create;
            });

        return services;
    }

    /// <summary>Activa el middleware de excepciones y las respuestas para códigos de estado sin cuerpo.</summary>
    public static IApplicationBuilder UseErrorHandling(this IApplicationBuilder app)
    {
        app.UseExceptionHandler();
        app.UseStatusCodePages();

        return app;
    }
}
