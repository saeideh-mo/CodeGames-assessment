using MiniSimulator.Application.Dtos;
using MiniSimulator.Application.QueryContracts;
using MiniSimulator.Application.ServiceContracts;
using MiniSimulator.Application.Services;
using MiniSimulator.Domain.Entities;
using MiniSimulator.Domain.LogicServiceContract;
using Moq;
using Match = MiniSimulator.Domain.Entities.Match;

namespace MiniSimulator.Application.Tests.Services
{
    public class TeamPositionCalculatorServiceTest
    {
        private readonly Mock<ITeamStatusQueries> _teamStatusQueries = new();
        private readonly Mock<IMatchQueries> _matchQueries = new();
        private readonly Mock<ITieBreakerService> _tieBreakerService = new();
        private readonly ITeamPositionCalculatorService _service;

        public TeamPositionCalculatorServiceTest()
        {
            _service = new TeamPositionCalculatorService(
                _teamStatusQueries.Object,
                _matchQueries.Object,
                _tieBreakerService.Object);
        }

        [Fact]
        public async Task CalculateTeamPositionsAsync_SortsByPointsThenGoalDiffThenGoalsFor()
        {
            // Arrange
            // Unsorted input deliberately
            var statuses = new List<TeamStatus>
            {
                NewStatus(1, 3,"Team C", points:14, gf:15, ga:7),   // Lower points
                NewStatus(2, 1,"Team A", points:15, gf:12, ga:4),   // Points 15, GD 8, GF 12
                NewStatus(3, 4,"Team D", points:15, gf:11, ga:4),   // Points 15, GD 7
                NewStatus(4, 2,"Team B", points:15, gf:11, ga:3),   // Points 15, GD 8, GF 11 (after A)
            };

            _teamStatusQueries
                .Setup(q => q.GetTeamStatusesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(statuses);

            _matchQueries
                .Setup(q => q.GetMatchScheduleAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Match>());

            List<TeamStatus>? baseSortedSeen = null;
            _tieBreakerService
                .Setup(tb => tb.ApplyHeadToHead(It.IsAny<List<TeamStatus>>(), It.IsAny<List<Match>>()))
                .Callback<List<TeamStatus>, List<Match>>((sorted, _) => baseSortedSeen = new List<TeamStatus>(sorted))
                .Returns<List<TeamStatus>, List<Match>>((sorted, _) => sorted); // no reordering

            // Act
            var result = await _service.CalculateTeamPositionsAsync();

            // Assert
            // Assert base sort passed to tie breaker
            Assert.NotNull(baseSortedSeen);
            Assert.Equal(new[] { "Team A", "Team B", "Team D", "Team C" }, baseSortedSeen!.Select(s => s.Team!.Name).ToArray());

            // Final DTO order and positions
            Assert.Equal(4, result.Count);
            Assert.Equal(new[] { "Team A", "Team B", "Team D", "Team C" }, result.Select(r => r.Team).ToArray());
            Assert.Equal(new[] { 1, 2, 3, 4 }, result.Select(r => r.Position).ToArray());

            // Goal difference computed (A: 12-4 = 8 etc.)
            var a = result.Single(r => r.Team == "Team A");
            Assert.Equal(8, a.GoalDifference);

            _teamStatusQueries.Verify(q => q.GetTeamStatusesAsync(It.IsAny<CancellationToken>()), Times.Once);
            _matchQueries.Verify(q => q.GetMatchScheduleAsync(It.IsAny<CancellationToken>()), Times.Once);
            _tieBreakerService.Verify(tb => tb.ApplyHeadToHead(It.IsAny<List<TeamStatus>>(), It.IsAny<List<Match>>()), Times.Once);
        }

        [Fact]
        public async Task CalculateTeamPositionsAsync_NoStatuses_ReturnsEmpty()
        {
            _teamStatusQueries
                .Setup(q => q.GetTeamStatusesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<TeamStatus>());

            _matchQueries
                .Setup(q => q.GetMatchScheduleAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Match>());

            _tieBreakerService
                .Setup(tb => tb.ApplyHeadToHead(It.IsAny<List<TeamStatus>>(), It.IsAny<List<Match>>()))
                .Returns<List<TeamStatus>, List<Match>>((s, _) => s);

            List<TeamPositionDto> result = await _service.CalculateTeamPositionsAsync();

            Assert.Empty(result);
        }

        [Fact]
        public async Task CalculateTeamPositionsAsync_MapsAllFieldsCorrectly()
        {
            var status = NewStatus(1, 10, "Team X", points: 11, gf: 9, ga: 6, wins: 3, draws: 2, losses: 1);

            _teamStatusQueries
                .Setup(q => q.GetTeamStatusesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<TeamStatus> { status });

            var match = new Match() { Id = 1, HomeTeamId = 10, AwayTeamId = 20, IsPlayed = true, Round = 1 };
            _matchQueries
                .Setup(q => q.GetMatchScheduleAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Match>() { match });

            _tieBreakerService
                .Setup(tb => tb.ApplyHeadToHead(It.IsAny<List<TeamStatus>>(), It.IsAny<List<Match>>()))
                .Returns<List<TeamStatus>, List<Match>>((s, _) => s);

            List<TeamPositionDto> result = await _service.CalculateTeamPositionsAsync();

            var dto = Assert.Single(result);
            Assert.Equal(1, dto.Position);
            Assert.Equal("Team X", dto.Team);
            Assert.Equal(status.Points, dto.Points);
            Assert.Equal(status.GoalsFor, dto.GoalsFor);
            Assert.Equal(status.GoalsAgainst, dto.GoalsAgainst);
            Assert.Equal(status.GoalsFor - status.GoalsAgainst, dto.GoalDifference);
            Assert.Equal(status.Wins, dto.Wins);
            Assert.Equal(status.Draws, dto.Draws);
            Assert.Equal(status.Losses, dto.Losses);
            Assert.Equal(status.Played, dto.Played);
        }

        private static TeamStatus NewStatus(
            int id,
            int teamId,
            string name,
            int points,
            int gf,
            int ga,
            int wins = 0,
            int draws = 0,
            int losses = 0,
            int played = 0)
        {
            if (played == 0 && (wins + draws + losses) > 0)
                played = wins + draws + losses;

            return new TeamStatus
            {
                Id = id,
                TeamId = teamId,
                Team = new Team { Id = teamId, Name = name, Strength = new Random().Next(1, 11) },
                Points = points,
                GoalsFor = gf,
                GoalsAgainst = ga,
                Wins = wins,
                Draws = draws,
                Losses = losses,
                Played = played == 0 ? wins + draws + losses : played
            };
        }

    }
}
