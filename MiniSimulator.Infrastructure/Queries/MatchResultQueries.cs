using MiniSimulator.Application.QueryContracts;
using MiniSimulator.Domain.Entities;

namespace MiniSimulator.Infrastructure.Queries
{
    /// <summary>
    /// Provides query operations for managing and inserting match results in the database.
    /// </summary>
    public class MatchResultQueries : IMatchResultQueries
    {
        private readonly SimulatorDbContext _dbContext;
        public MatchResultQueries(SimulatorDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <inheritdoc/>
        public async Task InsertMatchResultsAsync(List<MatchResult> matchResults, CancellationToken cancellationToken = default)
        {
            await _dbContext.MatchResults.AddRangeAsync(matchResults, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
