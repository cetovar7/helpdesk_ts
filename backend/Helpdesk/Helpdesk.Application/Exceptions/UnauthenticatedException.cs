namespace Helpdesk.Application.Exceptions;

public class UnauthenticatedException : Exception
{
    public UnauthenticatedException() : base("La operación requiere un usuario autenticado.") { }
    public UnauthenticatedException(string message) : base(message) { }
}
