namespace Helpdesk.Application.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string resource, object key) : base($"{resource} con id '{key}' no existe.") { }
}
