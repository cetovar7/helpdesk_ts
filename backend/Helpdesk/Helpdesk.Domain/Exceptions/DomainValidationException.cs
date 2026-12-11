namespace Helpdesk.Domain.Exceptions;

/// <summary>Un dato no cumple las reglas del dominio. Se traduce a 400.</summary>
public class DomainValidationException : DomainException
{
    public DomainValidationException(string field, string message) : base(message) { Field = field; }

    public string Field { get; }
}
