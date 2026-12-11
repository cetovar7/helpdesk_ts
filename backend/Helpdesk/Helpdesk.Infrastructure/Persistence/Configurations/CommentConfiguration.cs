using Helpdesk.Domain.Entities;
using Helpdesk.Domain.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Helpdesk.Infrastructure.Persistence.Configurations
{
    public class CommentConfiguration : IEntityTypeConfiguration<Comment>
    {
        public void Configure(EntityTypeBuilder<Comment> builder)
        {
            builder.ToTable("Comments");
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Text).IsRequired().HasMaxLength(TicketRules.CommentMaxLength);
            builder.Property(c => c.CreatedBy).IsRequired().HasMaxLength(TicketRules.UserMaxLength);
            builder.Property(c => c.CreatedAt).IsRequired();

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(c => c.CreatedBy)
                .HasPrincipalKey(u => u.Email)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(c => new { c.TicketId, c.CreatedAt });
        }
    }
}
