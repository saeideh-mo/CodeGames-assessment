using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiniSimulator.Domain.Entities;

namespace MiniSimulator.Infrastructure.Configuration
{
    /// <summary>
    /// Configures the entity type <see cref="MatchResult"/> for use with Entity Framework Core.
    /// </summary>
    internal sealed class MatchResultConfiguration:IEntityTypeConfiguration<MatchResult>
    {
        /// <inheritdoc/>
        public void Configure(EntityTypeBuilder<MatchResult> builder)
        {
            builder.HasKey(mr => mr.Id);
            builder.Property(mr => mr.Id).IsRequired().ValueGeneratedOnAdd();
            builder.Property(mr => mr.MatchId).IsRequired();
            builder.HasOne(mr => mr.Match)
                   .WithOne(m => m.MatchResult)
                   .HasForeignKey<MatchResult>(mr => mr.MatchId);

        }
    }
}
