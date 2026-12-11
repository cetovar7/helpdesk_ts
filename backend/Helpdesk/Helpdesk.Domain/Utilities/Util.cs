using Helpdesk.Domain.Exceptions;

namespace Helpdesk.Utilities
{
    public static class Util
    {
        public static string Text(string? value, string field, int minLength, int maxLength)
        {
            var text = value?.Trim() ?? string.Empty;

            if (text.Length == 0)
            {
                throw new DomainValidationException(field, $"El campo {field} es obligatorio.");
            }

            if (text.Length < minLength || text.Length > maxLength)
            {
                throw new DomainValidationException(field, $"El campo {field} debe tener entre {minLength} y {maxLength} caracteres.");
            }

            if (text.Any(c => char.IsControl(c) && c is not ('\n' or '\r' or '\t')))
            {
                throw new DomainValidationException(field, $"El campo {field} contiene caracteres no permitidos.");
            }

            return text;
        }

        public static TEnum DefinedEnum<TEnum>(TEnum value, string field)
            where TEnum : struct, Enum
        {
            if (!Enum.IsDefined(value))
            {
                throw new DomainValidationException(field, $"El valor '{value}' no es válido para {field}.");
            }

            return value;
        }

        public static DateTime Now()
        {
            var clock = TimeProvider.System;
            return clock.GetUtcNow().UtcDateTime;
        }


    }
}
