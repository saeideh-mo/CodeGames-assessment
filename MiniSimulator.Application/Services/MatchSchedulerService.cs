using MiniSimulator.Application.Dtos;
using MiniSimulator.Application.QueryContracts;
using MiniSimulator.Application.ServiceContracts;
using MiniSimulator.Domain.Entities;
using MiniSimulator.Domain.LogicServiceContract;

namespace MiniSimulator.Application.Services
{
    /// <summary>
    /// Provides functionality to generate and manage match schedules for teams.
    /// </summary>
    public class MatchSchedulerService : IMatchSchedulerService
    {
        private readonly ITeamQueries _teamQueries;
        private readonly IMatchQueries _matchQueries;
        private readonly IMatchScheduleGenerator _matchScheduleGenerator;

        public MatchSchedulerService(ITeamQueries teamQueries, IMatchQueries matchQueries, IMatchScheduleGenerator matchScheduleGenerator)
        {
            _teamQueries = teamQueries;
            _matchQueries = matchQueries;
            _matchScheduleGenerator = matchScheduleGenerator;
        }

        /// <inheritdoc/>
        public async Task<List<MatchDto>> CreateRoundsAsync(CancellationToken cancellationToken = default)
        {
            //Deleting existing matches before the new scheduling.
            await _matchQueries.DeleteMatchInfoAsync(cancellationToken);

            List<Team> teamList = await _teamQueries.GetAllTeamsAsync(cancellationToken);

            IReadOnlyList<Match> newMatches = _matchScheduleGenerator.GenerateSchedule(teamList);

            await _matchQueries.InsertMatchAsync(newMatches, cancellationToken);

            return newMatches.Select(m => new MatchDto
            {
                Home = teamList.First(t => t.Id == m.HomeTeamId).Name,
                Away = teamList.First(t => t.Id == m.AwayTeamId).Name,
                Round = m.Round,
                IsMatchPlayed = m.IsPlayed
            }).ToList();
        }
    }
}
