using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

namespace Helpdesk.Api.Filters;

internal static class ModelBindingMessages
{
    /// <summary>
    /// Mensajes de error de binding en español, coherentes con el resto de la API
    /// </summary>
    /// <param name="messages"></param>
    public static void UseSpanishMessages(this DefaultModelBindingMessageProvider messages)
    {
        messages.SetAttemptedValueIsInvalidAccessor((value, field) => $"El valor '{value}' no es válido para {field}.");
        messages.SetValueIsInvalidAccessor(value => $"El valor '{value}' no es válido.");
        messages.SetValueMustBeANumberAccessor(field => $"El campo {field} debe ser un número.");
        messages.SetMissingBindRequiredValueAccessor(field => $"Falta un valor para {field}.");
        messages.SetMissingKeyOrValueAccessor(() => "Se requiere un valor.");
        messages.SetMissingRequestBodyRequiredValueAccessor(() => "El cuerpo de la petición es obligatorio.");
        messages.SetValueMustNotBeNullAccessor(value => $"El valor '{value}' no es válido.");
        messages.SetNonPropertyAttemptedValueIsInvalidAccessor(value => $"El valor '{value}' no es válido.");
        messages.SetNonPropertyUnknownValueIsInvalidAccessor(() => "El valor indicado no es válido.");
        messages.SetNonPropertyValueMustBeANumberAccessor(() => "El campo debe ser un número.");
        messages.SetUnknownValueIsInvalidAccessor(field => $"El valor indicado no es válido para {field}.");
    }
}
