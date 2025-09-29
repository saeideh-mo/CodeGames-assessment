using Moq;
using MiniSimulator.Application.QueryContracts;
using MiniSimulator.Domain.LogicServiceContract;
using MiniSimulator.Application.ServiceContracts;
using MiniSimulator.Application.Services;
using MiniSimulator.Domain.Entities;
using Match = MiniSimulator.Domain.Entities.Match;

namespace MiniSimulator.Application.Tests.Services
{
    public class MatchSchedulerServiceTest
    {
        private readonly Mock<ITeamQueries> _teamQueries = new Mock<ITeamQueries>();
        private readonly Mock<IMatchQueries> _matchQueries = new Mock<IMatchQueries>();
        private readonly Mock<IMatchScheduleGenerator> _matchScheduleGenerator = new Mock<IMatchScheduleGenerator>();

        private readonly IMatchSchedulerService _matchSchedulerService;
        public MatchSchedulerServiceTest()
        {
            _matchSchedulerService = new MatchSchedulerService(
                _teamQueries.Object,
                _matchQueries.Object,
                _matchScheduleGenerator.Object);
        }

        [Fact]
        public async Task CreateRoundsAsync_ShouldReturnScheduledMatches()
        {
            // Arrange
            var teams = new List<Team>
            {
                new Team { Id = 1, Name = "Team A", Strength=10 },
                new Team { Id = 2, Name = "Team B", Strength=8 },
                new Team { Id = 3, Name = "Team C", Strength=6 },
                new Team { Id = 4, Name = "Team D", Strength=4 }
            };

            var generatedMatches = new List<Match>
            {
                new Match {Id=1, HomeTeamId = 1, AwayTeamId = 4, Round = 1, IsPlayed = false },
                new Match {Id=2, HomeTeamId = 2, AwayTeamId = 3, Round = 1, IsPlayed = false },
                new Match {Id=3, HomeTeamId = 1, AwayTeamId = 3, Round = 2, IsPlayed = false },
                new Match {Id=4, HomeTeamId = 4, AwayTeamId = 2, Round = 2, IsPlayed = false },
                new Match {Id=5, HomeTeamId = 1, AwayTeamId = 2, Round = 3, IsPlayed = false },
                new Match {Id=6, HomeTeamId = 3, AwayTeamId = 4, Round = 3, IsPlayed = false },
            };

            _teamQueries.Setup(tq => tq.GetAllTeamsAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(teams);

            _matchScheduleGenerator.Setup(msg => msg.GenerateSchedule(It.IsAny<List<Team>>()))
                .Returns(generatedMatches);

            // Act
            var result = await _matchSchedulerService.CreateRoundsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(6, result.Count);
            Assert.Contains(result, m => m.Home == "Team A" && m.Away == "Team D" && m.Round == 1 && m.IsMatchPlayed == false);
            Assert.Contains(result, m => m.Home == "Team B" && m.Away == "Team C" && m.Round == 1 && m.IsMatchPlayed == false);
            Assert.Contains(result, m => m.Home == "Team A" && m.Away == "Team C" && m.Round == 2 && m.IsMatchPlayed == false);
            Assert.Contains(result, m => m.Home == "Team D" && m.Away == "Team B" && m.Round == 2 && m.IsMatchPlayed == false);
            Assert.Contains(result, m => m.Home == "Team A" && m.Away == "Team B" && m.Round == 3 && m.IsMatchPlayed == false);
            Assert.Contains(result, m => m.Home == "Team C" && m.Away == "Team D" && m.Round == 3 && m.IsMatchPlayed == false);
            _matchQueries.Verify(mq => mq.DeleteMatchInfoAsync(It.IsAny<CancellationToken>()), Times.Once);
            _matchQueries.Verify(mq => mq.InsertMatchAsync(It.IsAny<IReadOnlyList<Match>>(), It.IsAny<CancellationToken>()), Times.Once);
            _teamQueries.Verify(t => t.GetAllTeamsAsync(It.IsAny<CancellationToken>()), Times.Once);
            _matchScheduleGenerator.Verify(g => g.GenerateSchedule(It.Is<List<Team>>(l => l.Count == teams.Count)), Times.Once);

        }
    }
}
