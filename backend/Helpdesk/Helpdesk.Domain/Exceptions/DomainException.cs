namespace Helpdesk.Domain.Exceptions;

/// <summary>Error base para las reglas de negocio del dominio.</summary>
public abstract class DomainException : Exception
{
    protected DomainException(string message) : base(message) { }
}
