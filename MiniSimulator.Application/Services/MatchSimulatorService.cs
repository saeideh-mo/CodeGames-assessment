using MiniSimulator.Application.Dtos;
using MiniSimulator.Application.QueryContracts;
using MiniSimulator.Application.ServiceContracts;
using MiniSimulator.Domain.Entities;
using MiniSimulator.Domain.LogicServiceContract;

namespace MiniSimulator.Application.Services
{
    /// <summary>
    /// Provides functionality to simulate matches for a given round, generating results and updating team statuses.
    /// </summary>
    public class MatchSimulatorService : IMatchSimulatorService
    {
        private readonly IMatchQueries _matchQueries;
        private readonly IMatchResultQueries _matchResultQueries;
        private readonly ITeamStatusQueries _teamStatusQueries;
        private readonly IScoreGenerator _scoreGenerator;
        public MatchSimulatorService(IMatchQueries matchQueries,
            IMatchResultQueries matchResultQueries,
            ITeamStatusQueries teamStatusQueries,
            IScoreGenerator scoreGenerator)
        {
            _matchQueries = matchQueries;
            _matchResultQueries = matchResultQueries;
            _teamStatusQueries = teamStatusQueries;
            _scoreGenerator = scoreGenerator;
        }

        /// <inheritdoc/>
        public async Task<List<MatchResultDto>> SimulateAsync(int round, CancellationToken cancellationToken = default)
        {
            // 1) load matches for this round (not played yet) with teams
            var scheduledMatches = await _matchQueries.GetMatchScheduleAsync(round, cancellationToken);
            if (scheduledMatches.Count == 0)
            {
                // No scheduled matches found;
                return new List<MatchResultDto>();
            }

            // get unique team ids that are playing this round
            List<int> teamIds = scheduledMatches
                 .SelectMany(m => new[] { m.HomeTeamId, m.AwayTeamId })
                 .ToList();

            // Validate: any team appears more than once -> scheduling logic broken
            var duplicateTeam = teamIds
                .GroupBy(id => id)
                .FirstOrDefault(g => g.Count() > 1);

            if (duplicateTeam != null)
            {
                throw new InvalidOperationException(
                    $"Team {duplicateTeam.Key} appears {duplicateTeam.Count()} times in round {round} schedule.");
            }


            // 2) get team statuses 
            List<TeamStatus> currentTeamStatuses = await _teamStatusQueries.GetTeamStatusesAsync(teamIds, cancellationToken);

            var matchResults = new List<MatchResult>();
            var dtos = new List<MatchResultDto>();

            // 3) simulate 
            foreach (var match in scheduledMatches.Where(m => m.MatchResult == null))
            {
                if (match.HomeTeam == null)
                {
                    throw new InvalidOperationException($"HomeTeam is null for match {match.Id} in round {round}.");
                }
                if (match.AwayTeam == null)
                {
                    throw new InvalidOperationException($"AwayTeam is null for match {match.Id} in round {round}.");
                }

                (int homeGoals, int awayGoals) = _scoreGenerator.Generate(match.HomeTeam, match.AwayTeam);
                // add result
                matchResults.Add(new MatchResult
                {
                    MatchId = match.Id,
                    HomeGoals = homeGoals,
                    AwayGoals = awayGoals
                });

                await UpdateStatuses(currentTeamStatuses, match, homeGoals, awayGoals, cancellationToken);

                // mark match as played 
                match.IsPlayed = true;
                dtos.Add(new MatchResultDto
                {
                    Home = match.HomeTeam.Name,
                    Away = match.AwayTeam.Name,
                    Round = round,
                    HomeScore = homeGoals,
                    AwayScore = awayGoals,
                });
            }

            await PersistResults(matchResults, scheduledMatches, cancellationToken);
            return dtos;

        }

        /// <summary>
        /// Updates the statuses of the home and away teams based on the results of a match.
        /// </summary>
        /// <remarks>This method updates the number of matches played, goals scored, goals conceded, and
        /// points for both the home and away teams. It also updates the win, loss, and draw counts based on the match
        /// result. The updated statuses are persisted asynchronously.</remarks>
        /// <param name="statuses">A list of existing team statuses to be updated. This list is used to retrieve or create the statuses for the
        /// teams involved in the match.</param>
        /// <param name="match">The match containing the identifiers of the home and away teams.</param>
        /// <param name="homeGoals">The number of goals scored by the home team.</param>
        /// <param name="awayGoals">The number of goals scored by the away team.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        private async Task UpdateStatuses(List<TeamStatus> statuses, Match match, int homeGoals, int awayGoals, CancellationToken cancellationToken)
        {
            TeamStatus homeStatus = await GetOrCreateStatus(statuses, match.HomeTeamId, cancellationToken);
            TeamStatus awayStatus = await GetOrCreateStatus(statuses, match.AwayTeamId, cancellationToken);

            homeStatus.Played++;
            awayStatus.Played++;
            homeStatus.GoalsFor += homeGoals;
            homeStatus.GoalsAgainst += awayGoals;
            awayStatus.GoalsFor += awayGoals;
            awayStatus.GoalsAgainst += homeGoals;

            if (homeGoals > awayGoals)
            {
                homeStatus.Wins++;
                homeStatus.Points += 3;
                awayStatus.Losses++;
            }
            else if (awayGoals > homeGoals)
            {
                awayStatus.Wins++;
                awayStatus.Points += 3;
                homeStatus.Losses++;
            }
            else
            {
                homeStatus.Draws++;
                awayStatus.Draws++;
                homeStatus.Points++;
                awayStatus.Points++;
            }
            var teamStatuses = new List<TeamStatus> { homeStatus, awayStatus };
            await _teamStatusQueries.UpdateTeamStatusAsync(teamStatuses, cancellationToken);
        }

        /// <summary>
        /// Retrieves an existing <see cref="TeamStatus"/> for the specified team ID from the provided list,  or creates
        /// and persists a new <see cref="TeamStatus"/> if none exists.
        /// </summary>
        /// <param name="teamStatuses">The list of existing team statuses to search.</param>
        /// <param name="teamId">The unique identifier of the team for which the status is being retrieved or created.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>The existing <see cref="TeamStatus"/> if found; otherwise, a newly created and persisted <see
        /// cref="TeamStatus"/>.</returns>
        private async Task<TeamStatus> GetOrCreateStatus(List<TeamStatus> teamStatuses, int teamId, CancellationToken cancellationToken)
        {
            var existing = teamStatuses.FirstOrDefault(ts => ts.TeamId == teamId);
            if (existing != null)
            {
                return existing;
            }

            var newTeamStatus = new TeamStatus
            {
                TeamId = teamId
            };
            teamStatuses.Add(newTeamStatus);
            await _teamStatusQueries.InsetTeamStatusAsync(new List<TeamStatus> { newTeamStatus }, cancellationToken);
            return newTeamStatus;
        }

        /// <summary>
        /// Persists the provided match results and updates the corresponding matches in the data store.
        /// </summary>
        /// <param name="results">A list of match results to be inserted into the data store. Cannot be empty.</param>
        /// <param name="matches">A list of matches to be updated in the data store. Cannot be empty.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        private async Task PersistResults(List<MatchResult> results, List<Match> matches, CancellationToken cancellationToken)
        {
            if (results.Count != 0 && matches.Count != 0)
            {
                await _matchResultQueries.InsertMatchResultsAsync(results, cancellationToken);
                await _matchQueries.UpdateMatchesAsync(matches, cancellationToken);
            }
        }
    }
}
