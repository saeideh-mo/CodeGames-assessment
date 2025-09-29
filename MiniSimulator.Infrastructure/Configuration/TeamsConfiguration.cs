using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiniSimulator.Domain.Entities;

namespace MiniSimulator.Infrastructure.Configuration
{
   /// <summary>
   /// Configures the entity type <see cref="Team"/> for use with Entity Framework Core.
   /// </summary>
    internal sealed class TeamsConfiguration : IEntityTypeConfiguration<Team>
    {
        /// <inheritdoc/>
        public void Configure(EntityTypeBuilder<Team> builder)
        {
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Id).IsRequired().ValueGeneratedOnAdd();
            builder.Property(t => t.Name).IsRequired().HasMaxLength(100);
            builder.Property(t => t.Strength).IsRequired();
            builder.Property(t => t.Country).IsRequired().HasMaxLength(100);
            // Seed Teams
            var teams = new List<Team>
            {
                new() { Id = 1, Name = "Team A", Strength = 8, Country = "Netherlands" },
                new() { Id = 2, Name = "Team B", Strength = 5, Country = "Germany" },
                new() { Id = 3, Name = "Team C", Strength = 2, Country = "France" },
                new() { Id = 4, Name = "Team D", Strength = 3, Country = "Spain" }
            };

            builder.HasData(teams);
        }
    }
}
