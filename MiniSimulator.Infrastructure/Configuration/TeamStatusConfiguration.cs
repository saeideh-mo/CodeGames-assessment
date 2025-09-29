using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiniSimulator.Domain.Entities;

namespace MiniSimulator.Infrastructure.Configuration
{
    /// <summary>
    /// Configures the entity type for <see cref="TeamStatus"/>.
    /// </summary>
    internal sealed class TeamStatusConfiguration : IEntityTypeConfiguration<TeamStatus>
    {
        /// <inheritdoc/>
        public void Configure(EntityTypeBuilder<TeamStatus> builder)
        {
            builder.HasKey(ts => ts.Id);
            builder.Property(ts => ts.Id).IsRequired().ValueGeneratedOnAdd();
            builder.Property(ts => ts.TeamId).IsRequired();
            builder.HasOne(ts => ts.Team)
                   .WithOne(t => t.Status)
                   .HasForeignKey<TeamStatus>(ts => ts.TeamId);
        }
    }
}
