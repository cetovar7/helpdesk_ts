using Helpdesk.Domain.Enums;
using Helpdesk.Domain.Rules;
using Helpdesk.Utilities;

namespace Helpdesk.Domain.Entities;

public class User
{
    private User()
    {
        Email = string.Empty;
        DisplayName = string.Empty;
        PasswordHash = string.Empty;
    }

    public int Id { get; private set; }

    public string Email { get; private set; }

    public string DisplayName { get; private set; }

    public string PasswordHash { get; private set; }

    public UserRoleEnum Role { get; private set; }

    public static User Create(string email, string displayName, string passwordHash, UserRoleEnum role)
    {
        return new User
        {
            Email = Util.Text(email, nameof(Email), 1, TicketRules.UserMaxLength).ToLower(),
            DisplayName = Util.Text(displayName, nameof(DisplayName), 1, TicketRules.DisplayNameMaxLength),
            PasswordHash = Util.Text(passwordHash, nameof(PasswordHash), 1, TicketRules.PasswordHashMaxLength),
            Role = Util.DefinedEnum(role, nameof(Role))
        };
    }
}
