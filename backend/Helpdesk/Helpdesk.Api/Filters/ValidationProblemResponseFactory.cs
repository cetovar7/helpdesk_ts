using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Helpdesk.Api.Filters;

/// <summary>
/// Filtro de validación de modelo: personaliza la respuesta 400 que genera [ApiController]
/// (ModelStateInvalidFilter) para que sea un ValidationProblemDetails consistente con el resto de la API.
/// </summary>
internal static class ValidationProblemResponseFactory
{
    public static IActionResult Create(ActionContext context)
    {
        var modelState = new ModelStateDictionary();

        foreach (var item in context.ModelState)
        {
            var key = item.Key;

            foreach (var error in item.Value.Errors)
            {
                if (key == "")
                {
                    modelState.AddModelError("body", error.ErrorMessage);
                }
                else if (key == "$")
                {
                    modelState.AddModelError("body", "El cuerpo de la petición no es un JSON válido.");
                }
                else if (key.StartsWith("$."))
                {
                    var field = ToPascalCase(key.Substring(2));
                    modelState.AddModelError(field, $"El valor de {field} no es válido.");
                }
                else
                {
                    modelState.AddModelError(key, error.ErrorMessage);
                }
            }
        }

        // Se registran solo los nombres de los campos inválidos, nunca sus valores (podrían ser datos sensibles).
        var logger = context.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(ValidationProblemResponseFactory).FullName!);
        
        logger.LogWarning($"Petición rechazada con 400 en {context.HttpContext.Request.Method} {context.HttpContext.Request.Path}: datos inválidos en {string.Join(", ", modelState.Keys)}");

        var factory = context.HttpContext.RequestServices.GetRequiredService<ProblemDetailsFactory>();
        var problem = factory.CreateValidationProblemDetails(context.HttpContext, modelState, StatusCodes.Status400BadRequest);

        return new BadRequestObjectResult(problem)
        {
            ContentTypes = { "application/problem+json" }
        };
    }

    private static string ToPascalCase(string name)
    {
        return char.ToUpper(name[0]) + name.Substring(1);
    }
}
