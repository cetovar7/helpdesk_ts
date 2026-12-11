using Helpdesk.Domain.Entities;
using Helpdesk.Domain.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Helpdesk.Infrastructure.Persistence.Configurations
{
    public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
    {
        public void Configure(EntityTypeBuilder<Ticket> builder)
        {
            builder.ToTable("Tickets");
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Title).IsRequired().HasMaxLength(TicketRules.TitleMaxLength);
            builder.Property(t => t.Description).IsRequired().HasMaxLength(TicketRules.DescriptionMaxLength);
            builder.Property(t => t.Priority).IsRequired();
            builder.Property(t => t.Status).IsRequired();
            builder.Property(t => t.CreatedBy).IsRequired().HasMaxLength(TicketRules.UserMaxLength);
            builder.Property(t => t.CreatedAt).IsRequired();

            builder.HasMany(t => t.Comments)
                .WithOne()
                .HasForeignKey(c => c.TicketId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(t => t.CreatedBy)
                .HasPrincipalKey(u => u.Email)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Navigation(t => t.Comments).UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.HasIndex(t => new { t.Status, t.Priority });
            builder.HasIndex(t => t.CreatedAt);
        }
    }
}
