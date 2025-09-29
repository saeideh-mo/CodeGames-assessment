using MiniSimulator.Domain.Entities;
using MiniSimulator.Domain.LogicServiceContract;

namespace MiniSimulator.Domain.LogicService
{
    /// <summary>
    /// Generates a match schedule.
    /// </summary>
    public sealed class MatchScheduleGenerator : IMatchScheduleGenerator
    {
        /// <inheritdoc/>
        public List<Match> GenerateSchedule(List<Team> teams)
        {
            if (teams == null || teams.Count < 2)
            {
                throw new InvalidOperationException("At least 2 teams are required.");
            }
            if (teams.Count % 2 != 0)
            {
                throw new InvalidOperationException("Team count must be even (no BYE handling here).");

            }

            int teamCount = teams.Count;
            int rounds = teamCount - 1;
            int matchesPerRound = teamCount / 2;

            var schedule = new List<Match>();

            for (int round = 0; round < rounds; round++)
            {
                for (int i = 0; i < matchesPerRound; i++)
                {
                    var home = teams[i];
                    var away = teams[teamCount - 1 - i];

                    schedule.Add(new Match
                    {
                        HomeTeamId = home.Id,
                        AwayTeamId = away.Id,
                        Round = round + 1,
                        IsPlayed = false
                    });
                }
                var lastTeam = teams[teamCount - 1];
                teams.RemoveAt(teamCount - 1);
                teams.Insert(1, lastTeam);
            }
            return schedule;
        }
    }
}
