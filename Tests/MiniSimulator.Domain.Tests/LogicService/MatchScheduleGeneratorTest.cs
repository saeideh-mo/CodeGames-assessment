using MiniSimulator.Domain.Entities;
using MiniSimulator.Domain.LogicService;

namespace MiniSimulator.Domain.Tests.LogicService
{
    public class MatchScheduleGeneratorTest
    {
        [Fact]
        public void GenerateSchedule_WithFourTeams_ProducesExpectedSchedule()
        {
            // Order matters for deterministic algorithm
            var teams = new List<Team>
            {
                new() { Id = 1, Name = "A" },
                new() { Id = 2, Name = "B" },
                new() { Id = 3, Name = "C" },
                new() { Id = 4, Name = "D" }
            };
            var generator = new MatchScheduleGenerator();
            var matches = generator.GenerateSchedule(teams);

            // 4 teams -> 3 rounds, 6 matches
            Assert.Equal(6, matches.Count);
            Assert.Equal(new[] { 1, 2, 3 }, matches.Select(m => m.Round).Distinct().OrderBy(r => r));

            // Group by round for readability
            var round1 = matches.Where(m => m.Round == 1).ToList();
            var round2 = matches.Where(m => m.Round == 2).ToList();
            var round3 = matches.Where(m => m.Round == 3).ToList();

            Assert.Equal(2, round1.Count);
            Assert.Equal(2, round2.Count);
            Assert.Equal(2, round3.Count);

            // Expected (from current rotation logic):
            // R1: A-D, B-C
            // R2: A-C, D-B
            // R3: A-B, C-D
            Assert.Contains(round1, m => m.HomeTeamId == 1 && m.AwayTeamId == 4);
            Assert.Contains(round1, m => m.HomeTeamId == 2 && m.AwayTeamId == 3);

            Assert.Contains(round2, m => m.HomeTeamId == 1 && m.AwayTeamId == 3);
            Assert.Contains(round2, m => m.HomeTeamId == 4 && m.AwayTeamId == 2);

            Assert.Contains(round3, m => m.HomeTeamId == 1 && m.AwayTeamId == 2);
            Assert.Contains(round3, m => m.HomeTeamId == 3 && m.AwayTeamId == 4);

            // Each unordered pair exactly once
            var unorderedPairs = matches
                .Select(m => m.HomeTeamId < m.AwayTeamId
                    ? (m.HomeTeamId, m.AwayTeamId)
                    : (m.AwayTeamId, m.HomeTeamId))
                .ToList();

            Assert.Equal(unorderedPairs.Count, unorderedPairs.Distinct().Count());
        }
        [Fact]
        public void GenerateSchedule_OddTeamCount_Throws()
        {
            var teams = new List<Team>
            {
                new Team { Id = 1, Name = "Team A", Strength=10 },
                new Team { Id = 2, Name = "Team B", Strength=8 },
                new Team { Id = 3, Name = "Team C", Strength=6 },
            };
            var generator = new MatchScheduleGenerator();

            var ex = Assert.Throws<InvalidOperationException>(
                () => generator.GenerateSchedule(teams));
            Assert.Contains("even", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void GenerateSchedule_NullList_Throws()
        {
            var generator = new MatchScheduleGenerator();
            var ex = Assert.Throws<InvalidOperationException>(
                () => generator.GenerateSchedule(null!));
            Assert.Contains("At least 2 teams", ex.Message);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        public void GenerateSchedule_LessThanTwoTeams_Throws(int teamCount)
        {
            var teams = CreateTeams(teamCount);
            var sut = new MatchScheduleGenerator();

            var ex = Assert.Throws<InvalidOperationException>(() => sut.GenerateSchedule(teams));
            Assert.Contains("At least 2 teams", ex.Message);
        }

        private static List<Team> CreateTeams(int count)
        {
            var teams = new List<Team>();

            for (int i = 1; i <= count; i++)
            {
                teams.Add(new Team
                {
                    Id = i,
                    Name = $"Team{i}",
                    Strength = i
                });
            }

            return teams;
        }
    }
}