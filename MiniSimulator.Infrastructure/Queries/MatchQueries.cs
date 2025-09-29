using Microsoft.EntityFrameworkCore;
using MiniSimulator.Application.QueryContracts;
using MiniSimulator.Domain.Entities;

namespace MiniSimulator.Infrastructure.Queries
{
    /// <summary>
    /// Provides methods for managing and querying match data, including retrieving match schedules, inserting new
    /// matches, updating match information, and deleting match records.
    /// </summary>
    public class MatchQueries : IMatchQueries
    {
        private readonly SimulatorDbContext _dbContext;
        public MatchQueries(SimulatorDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <inheritdoc/>
        public async Task DeleteMatchInfoAsync(CancellationToken cancellationToken = default)
        {
            await _dbContext.Matches.ExecuteDeleteAsync(cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<List<Match>> GetMatchScheduleAsync(int round, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Matches
                          .Include(x => x.HomeTeam)
                          .Include(x => x.AwayTeam)
                          .Where(m => !m.IsPlayed && m.Round == round)
                          .ToListAsync(cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<List<Match>> GetMatchScheduleAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.Matches
                .Select(m => new Match
                {
                    Id = m.Id,
                    HomeTeamId = m.HomeTeamId,
                    HomeTeam = m.HomeTeam == null ? null :
                    new Team
                    {
                        Id = m.HomeTeam!.Id,
                        Name = m.HomeTeam.Name
                    },
                    AwayTeamId = m.AwayTeamId,
                    AwayTeam = m.AwayTeam == null ? null :
                    new Team
                    {
                        Id = m.AwayTeam!.Id,
                        Name = m.AwayTeam.Name
                    },
                    MatchResult = m.MatchResult == null ? null :
                    new MatchResult
                    {
                        Id = m.Id,
                        MatchId = m.MatchResult!.MatchId,
                        HomeGoals = m.MatchResult.HomeGoals,
                        AwayGoals = m.MatchResult.AwayGoals
                    }
                })
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        /// <inheritdoc/>
        public async Task InsertMatchAsync(IReadOnlyList<Match> matches, CancellationToken cancellation = default)
        {
            await _dbContext.Matches.AddRangeAsync(matches, cancellation);
            await _dbContext.SaveChangesAsync(cancellation);
        }

        /// <inheritdoc/>
        public async Task UpdateMatchesAsync(List<Match> matches, CancellationToken cancellationToken = default)
        {

            if (matches == null || matches.Count == 0)
            {
                return;
            }

            var valid = matches
                .Where(m => m is not null && m.Id > 0)
                .GroupBy(m => m.Id) // remove potential duplicates keeping last occurrence
                .Select(g => g.Last()) // last wins if duplicates supplied
                .ToList();

            if (valid.Count == 0)
            {
                return;
            }

            var toTrueIds = valid.Where(m => m.IsPlayed)
                                 .Select(m => m.Id)
                                 .Distinct()
                                 .ToList();

            if (toTrueIds.Count > 0)
            {
                await _dbContext.Matches
                    .Where(m => toTrueIds.Contains(m.Id) && !m.IsPlayed)
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsPlayed, _ => true), cancellationToken);
            }
        }
    }
}
