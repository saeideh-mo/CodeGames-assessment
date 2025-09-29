using Microsoft.EntityFrameworkCore;
using MiniSimulator.Application.QueryContracts;
using MiniSimulator.Domain.Entities;

namespace MiniSimulator.Infrastructure.Queries
{
    /// <summary>
    /// Provides methods for querying and managing team status data in the database.
    /// </summary>
    public class TeamStatusQueries : ITeamStatusQueries
    {
        private readonly SimulatorDbContext _dbContext;
        public TeamStatusQueries(SimulatorDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <inheritdoc/>
        public async Task<List<TeamStatus>> GetTeamStatusesAsync(List<int> teamIds, CancellationToken cancellationToken = default)
        {
            return await _dbContext.TeamStatuses
                           .Where(ts => teamIds.Contains(ts.TeamId))
                           .ToListAsync(cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<List<TeamStatus>> GetTeamStatusesAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.TeamStatuses
                .Select(ts => new TeamStatus
                {
                    Id = ts.Id,
                    TeamId = ts.TeamId,
                    Team = new Team
                    {
                        Id = ts.Team!.Id,
                        Name = ts.Team.Name
                    },
                    Played = ts.Played,
                    Wins = ts.Wins,
                    Draws = ts.Draws,
                    Losses = ts.Losses,
                    GoalsFor = ts.GoalsFor,
                    GoalsAgainst = ts.GoalsAgainst,
                    Points = ts.Points,
                }).AsNoTracking()
                  .ToListAsync(cancellationToken);
        }

        /// <inheritdoc/>
        public async Task InsetTeamStatusAsync(List<TeamStatus> teamStatuses, CancellationToken cancellationToken = default)
        {
            if (teamStatuses == null || teamStatuses.Count == 0)
            {
                return;
            }
            await _dbContext.TeamStatuses.AddRangeAsync(teamStatuses, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

        }

        /// <inheritdoc/>
        public async Task UpdateTeamStatusAsync(List<TeamStatus> teamStatuses, CancellationToken cancellationToken = default)
        {
            if (teamStatuses == null || teamStatuses.Count == 0)
                return;

            var ids = teamStatuses.Select(s => s.Id).Distinct().ToList();

            var existing = await _dbContext.TeamStatuses
                .Where(ts => ids.Contains(ts.Id))
                .ToDictionaryAsync(ts => ts.Id, cancellationToken);

            var anyChanges = false;

            foreach (var incoming in teamStatuses)
            {
                if (!existing.TryGetValue(incoming.Id, out var current))
                    continue;

                if (current.TeamId != incoming.TeamId)
                    current.TeamId = incoming.TeamId;

                if (current.Played != incoming.Played)
                    current.Played = incoming.Played;

                if (current.Wins != incoming.Wins)
                    current.Wins = incoming.Wins;

                if (current.Draws != incoming.Draws)
                    current.Draws = incoming.Draws;

                if (current.Losses != incoming.Losses)
                    current.Losses = incoming.Losses;

                if (current.GoalsFor != incoming.GoalsFor)
                    current.GoalsFor = incoming.GoalsFor;

                if (current.GoalsAgainst != incoming.GoalsAgainst)
                    current.GoalsAgainst = incoming.GoalsAgainst;

                if (current.Points != incoming.Points)
                    current.Points = incoming.Points;

                anyChanges = true;
            }

            if (anyChanges)
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
        }
    }
}

