using Microsoft.EntityFrameworkCore;
using MiniSimulator.Domain.Entities;

namespace MiniSimulator.Infrastructure
{
    /// <summary>
    /// Represents the database context for the simulator application, providing access to the application's data
    /// models.
    /// </summary>
    public class SimulatorDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SimulatorDbContext"/> class using the specified options.
        /// </summary>
        /// <param name="options">The options to configure the database context. This typically includes the database provider and connection
        /// string.</param>
        public SimulatorDbContext(DbContextOptions<SimulatorDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// Gets or sets the collection of teams in the database.
        /// </summary>
        public DbSet<Team> Teams { get; set; }

        /// <summary>
        /// Gets or sets the collection of matches in the database.
        /// </summary>
        public DbSet<Match> Matches { get; set; }

        /// <summary>
        /// Gets or sets the collection of match results stored in the database.
        /// </summary>
        public DbSet<MatchResult> MatchResults { get; set; }

        /// <summary>
        /// Gets or sets the collection of team statuses in the database.
        /// </summary>
        public DbSet<TeamStatus> TeamStatuses { get; set; }
        
        /// <inheritdoc/>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SimulatorDbContext).Assembly);
        }
    }
}
