using MiniSimulator.Domain.Entities;
using MiniSimulator.Domain.LogicServiceContract;

namespace MiniSimulator.Domain.LogicService
{
    /// <summary>
    /// Provides functionality to resolve ties between teams based on head-to-head criteria.
    /// </summary>
    public class TieBreakerService : ITieBreakerService
    {
        /// <inheritdoc/>
        public List<TeamStatus> ApplyHeadToHead(List<TeamStatus> sortedTeams, List<Match> allMatches)
        {
            var result = new List<TeamStatus>();
            // 1️) Group teams by general criteria
            var tiesGroups = sortedTeams.GroupBy(t => new
            {
                t.Points,
                GoalDifference = t.GoalsFor - t.GoalsAgainst,
                t.GoalsFor,
                t.GoalsAgainst,
            });

            foreach (var group in tiesGroups)
            {
                var tiedTeams = group.ToList();

                if (tiedTeams.Count == 1)
                {
                    result.Add(tiedTeams[0]);
                    continue; // no tie, keep order
                }

                var tiedTeamsIds = tiedTeams.Select(t => t.TeamId).ToHashSet();

                // 2️) Get only matches among tied teams
                List<Match> tieMatches = GetHeadToHeadMatches(tiedTeamsIds, allMatches);

                // 3️) Build head-to-head stats
                var h2hStats = CalculateHeadToHeadStats(tiedTeams, tieMatches);

                // 4️) Sort tied teams by head-to-head rules
                var sortedGroup = tiedTeams
                    .OrderByDescending(t => h2hStats[t.TeamId].Points)
                    .ThenByDescending(t => h2hStats[t.TeamId].GD)
                    .ThenByDescending(t => h2hStats[t.TeamId].GF)
                    .ThenBy(t => h2hStats[t.TeamId].GA)
                    .ToList();

                result.AddRange(sortedGroup);
            }
            return result;
        }

        private static List<Match> GetHeadToHeadMatches(HashSet<int> tieId, List<Match> allMatches)
        {
            return allMatches.Where(m => m.MatchResult != null &&
                tieId.Contains(m.HomeTeamId) &&
                tieId.Contains(m.AwayTeamId))
                .ToList();
        }

        private static Dictionary<int, H2HStats> CalculateHeadToHeadStats(List<TeamStatus> tiedTeams, List<Match> matches)
        {
            var stats = tiedTeams.ToDictionary(t => t.TeamId, _ => new H2HStats());

            foreach (var m in matches)
            {
                int homeGoal = m.MatchResult!.HomeGoals;
                int awayGoal = m.MatchResult!.AwayGoals;

                // Home team
                stats[m.HomeTeamId].GF += homeGoal;
                stats[m.HomeTeamId].GA += awayGoal;
                stats[m.HomeTeamId].GD += homeGoal - awayGoal;

                // Away team
                stats[m.AwayTeamId].GF += awayGoal;
                stats[m.AwayTeamId].GA += homeGoal;
                stats[m.AwayTeamId].GD += awayGoal - homeGoal;

                // Points
                if (homeGoal > awayGoal)
                {
                    stats[m.HomeTeamId].Points += 3;
                }
                else if (homeGoal < awayGoal)
                {
                    stats[m.AwayTeamId].Points += 3;
                }
                else
                {
                    stats[m.HomeTeamId].Points += 1;
                    stats[m.AwayTeamId].Points += 1;
                }
            }

            return stats;
        }
    }

    /// <summary>
    /// Represents head-to-head statistics for a team or player, including points, goal difference, goals scored, and
    /// goals conceded.
    /// </summary>
    /// <remarks>This class is typically used to store and compare performance metrics in a head-to-head
    /// context, such as in sports competitions.</remarks>
    public class H2HStats
    {
        /// <summary>
        /// Gets or sets the number of points.
        /// </summary>
        public int Points { get; set; }

        /// <summary>
        /// Gets or sets the goal difference value.
        /// </summary>
        public int GD { get; set; }

        /// <summary>
        /// Gets or sets the GoalFor value.
        /// </summary>
        public int GF { get; set; }

        /// <summary>
        /// Gets or sets the number of goals against the team.
        /// </summary>
        public int GA { get; set; }
    }
}
