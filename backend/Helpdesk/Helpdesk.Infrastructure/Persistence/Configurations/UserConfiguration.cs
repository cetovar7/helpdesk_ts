using Helpdesk.Domain.Entities;
using Helpdesk.Domain.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Helpdesk.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Email).IsRequired().HasMaxLength(TicketRules.UserMaxLength);
        builder.Property(u => u.DisplayName).IsRequired().HasMaxLength(TicketRules.DisplayNameMaxLength);
        builder.Property(u => u.PasswordHash).IsRequired().HasMaxLength(TicketRules.PasswordHashMaxLength);
        builder.Property(u => u.Role).IsRequired();

        builder.HasAlternateKey(u => u.Email);
    }
}
