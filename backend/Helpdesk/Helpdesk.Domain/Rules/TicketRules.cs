namespace Helpdesk.Domain.Rules;

/// <summary>Límites de longitud de los campos del dominio.</summary>
public static class TicketRules
{
    public const int TitleMinLength = 5;
    public const int TitleMaxLength = 120;

    public const int DescriptionMinLength = 10;
    public const int DescriptionMaxLength = 2000;

    public const int CommentMinLength = 2;
    public const int CommentMaxLength = 1000;

    public const int UserMaxLength = 256;

    public const int DisplayNameMaxLength = 100;

    public const int PasswordHashMaxLength = 500;
}
