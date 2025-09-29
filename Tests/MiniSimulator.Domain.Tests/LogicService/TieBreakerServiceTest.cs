using MiniSimulator.Domain.Entities;
using MiniSimulator.Domain.LogicService;

namespace MiniSimulator.Domain.Tests.LogicService
{
    public class TieBreakerServiceTest
    {
        private readonly TieBreakerService _service = new TieBreakerService();

        [Fact]
        public void ApplyHeadToHead_NoTies_ReturnsSameOrder()
        {
            var teams = new List<TeamStatus>
            {
                NewStatus(1, "Team A", points:18, gf:20, ga:10),
                NewStatus(2, "Team B", points:16, gf:15, ga:10),
                NewStatus(3, "Team C", points:14, gf:12, ga:8),
                NewStatus(4, "Team D", points:10, gf:9, ga:5),

            };

            var result = _service.ApplyHeadToHead(teams, new List<Match>());

            Assert.Equal(teams, result); // same references, unchanged order
        }

        [Fact]
        public void ApplyHeadToHead_TwoTeamTie_UsesHeadToHeadMatch()
        {
            // Both teams identical in general standings -> tie
            var teamB = NewStatus(2, "Team B", points: 12, gf: 14, ga: 8);
            var teamA = NewStatus(1, "Team A", points: 12, gf: 14, ga: 8);

            // Intentionally provide base list in reverse of expected H2H outcome
            var baseSorted = new List<TeamStatus> { teamB, teamA };

            var matches = new List<Match>
            {
                MatchWithResult(homeId: 1, awayId: 2, homeGoals: 2, awayGoals: 1), // Team A beats Team B
            };

            var result = _service.ApplyHeadToHead(baseSorted, matches);

            Assert.Equal(new[] { teamA.Team!.Name, teamB.Team!.Name }, result.Select(t => t.Team!.Name).ToArray());
        }

        [Fact]
        public void ApplyHeadToHead_ThreeTeamTie_ResolvesByH2HPointsThenGDThenGF()
        {
            // Global stats identical -> all three tied
            var a = NewStatus(1, "Team A", points: 10, gf: 8, ga: 4);
            var b = NewStatus(2, "Team B", points: 10, gf: 8, ga: 4);
            var c = NewStatus(3, "Team C", points: 10, gf: 8, ga: 4);

            var baseSorted = new List<TeamStatus> { a, b, c }; // initial order

            // Head-to-head mini-league:
            // A 2-0 B  (A +3, GD +2)
            // B 1-0 C  (B +3, GD +1)
            // C 3-0 A  (C +3, GD +3)
            // All 3 points -> rank by H2H GD: C (3), A (2), B (1)
            var matches = new List<Match>
            {
                MatchWithResult(1, 2, 2, 0),
                MatchWithResult(2, 3, 1, 0),
                MatchWithResult(3, 1, 3, 0),

                // Noise (should be ignored): match involving only one tied team vs outside team
                MatchWithResult(1, 99, 5, 5),
                MatchWithResult(50, 2, 1, 1),
            };

            var result = _service.ApplyHeadToHead(baseSorted, matches);

            Assert.Equal(new[] { "Team C", "Team A", "Team B" }, result.Select(t => t.Team!.Name).ToArray());
        }
        private static TeamStatus NewStatus(int teamId, string name, int points, int gf, int ga)
        {
            return new TeamStatus
            {
                Id = teamId,
                TeamId = teamId,
                Team = new Team { Id = teamId, Name = name, Strength = 5 },
                Points = points,
                GoalsFor = gf,
                GoalsAgainst = ga
            };
        }
        private static Match MatchWithResult(int homeId, int awayId, int homeGoals, int awayGoals)
        {
            return new Match
            {
                HomeTeamId = homeId,
                AwayTeamId = awayId,
                IsPlayed = true,
                MatchResult = new MatchResult
                {
                    HomeGoals = homeGoals,
                    AwayGoals = awayGoals
                }
            };
        }
    }
}
