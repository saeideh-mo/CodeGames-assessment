using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiniSimulator.Domain.Entities;

namespace MiniSimulator.Infrastructure.Configuration
{
    /// <summary>
    /// Configures the entity type <see cref="Match"/> and its relationships for the database context.
    /// </summary>
    internal sealed class MatchConfiguration : IEntityTypeConfiguration<Match>
    {
        /// <inheritdoc/>
        public void Configure(EntityTypeBuilder<Match> builder)
        {

            builder.HasKey(m => m.Id);

            builder.Property(m => m.Id).IsRequired().ValueGeneratedOnAdd();
            builder.Property(m => m.HomeTeamId).IsRequired();
            builder.Property(m => m.AwayTeamId).IsRequired();

            builder.HasOne(m => m.HomeTeam)
                   .WithMany(t=>t.HomeMatches)
                   .HasForeignKey(m => m.HomeTeamId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.AwayTeam)
                   .WithMany(t=>t.AwayMatches)
                   .HasForeignKey(m => m.AwayTeamId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.MatchResult)
                   .WithOne(mr => mr.Match)
                   .HasForeignKey<MatchResult>(mr => mr.MatchId);
        }
    }
}