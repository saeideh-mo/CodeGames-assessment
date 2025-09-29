using Microsoft.EntityFrameworkCore;
using MiniSimulator.Application.QueryContracts;
using MiniSimulator.Domain.Entities;

namespace MiniSimulator.Infrastructure.Queries
{
    /// <summary>
    /// Provides query operations for retrieving team data from the database.
    /// </summary>
    public class TeamQueries : ITeamQueries
    {
        private readonly SimulatorDbContext _dbContext;
        public TeamQueries(SimulatorDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <inheritdoc/>
        public async Task<List<Team>> GetAllTeamsAsync(CancellationToken cancellation = default)
        {
            return await _dbContext.Teams.ToListAsync(cancellation);
        }
    }
}
