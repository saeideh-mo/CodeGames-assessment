using MiniSimulator.Application.Dtos;
using MiniSimulator.Application.QueryContracts;
using MiniSimulator.Application.ServiceContracts;
using MiniSimulator.Domain.LogicServiceContract;

namespace MiniSimulator.Application.Services
{
   /// <summary>
   /// Provides functionality to calculate the positions of teams in a league or tournament based on their performance
   /// metrics, such as points, goals, and matches played.
   /// </summary>
    public class TeamPositionCalculatorService : ITeamPositionCalculatorService
    {
        private readonly ITeamStatusQueries _teamStatusQueries;
        private readonly IMatchQueries _matchQueries;
        private readonly ITieBreakerService _tieBreakerService;
        public TeamPositionCalculatorService(ITeamStatusQueries teamStatusQueries, IMatchQueries matchQueries, ITieBreakerService tieBreakerService)
        {
            _teamStatusQueries = teamStatusQueries;
            _matchQueries = matchQueries;
            _tieBreakerService = tieBreakerService;
        }
        /// <inheritdoc/>
        public async Task<List<TeamPositionDto>> CalculateTeamPositionsAsync(CancellationToken cancellationToken = default)
        {
            var teamsStatus = await _teamStatusQueries.GetTeamStatusesAsync(cancellationToken);
            var matches = await _matchQueries.GetMatchScheduleAsync(cancellationToken);
            if (teamsStatus.Count == 0 )
            {
                return new List<TeamPositionDto>();
            }

            var baseSorted = teamsStatus
                .OrderByDescending(t => t.Points)
                .ThenByDescending(t => t.GoalsFor - t.GoalsAgainst) // Goal Difference
                .ThenByDescending(t => t.GoalsFor) // Goals For
                .ThenBy(t => t.GoalsAgainst) // Goals Against
                .ToList();

            var finalSorted = _tieBreakerService.ApplyHeadToHead(baseSorted, matches);

            var queryResult = finalSorted.Select((teamStatus, index) => new TeamPositionDto
            {
                Position = index + 1,
                Team = teamStatus.Team!.Name,
                Points = teamStatus.Points,
                GoalsFor = teamStatus.GoalsFor,
                GoalsAgainst = teamStatus.GoalsAgainst,
                GoalDifference = teamStatus.GoalsFor - teamStatus.GoalsAgainst,
                Draws = teamStatus.Draws,
                Losses = teamStatus.Losses,
                Played = teamStatus.Played,
                Wins = teamStatus.Wins
            }).ToList();

            return queryResult;
        }
    }
}
