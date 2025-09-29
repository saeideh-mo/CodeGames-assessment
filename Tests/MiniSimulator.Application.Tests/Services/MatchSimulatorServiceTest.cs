using MiniSimulator.Application.QueryContracts;
using MiniSimulator.Application.Services;
using MiniSimulator.Domain.Entities;
using MiniSimulator.Domain.LogicServiceContract;
using Moq;
using Match = MiniSimulator.Domain.Entities.Match;

namespace MiniSimulator.Application.Tests.Services
{
    public class MatchSimulatorServiceTest
    {
        private readonly Mock<IMatchQueries> _matchQueries = new();
        private readonly Mock<IMatchResultQueries> _matchResultQueries = new();
        private readonly Mock<ITeamStatusQueries> _teamStatusQueries = new();
        private readonly Mock<IScoreGenerator> _scoreGenerator = new();
        private readonly MatchSimulatorService _service;
        public MatchSimulatorServiceTest()
        {
            _service = new MatchSimulatorService(
            _matchQueries.Object,
            _matchResultQueries.Object,
            _teamStatusQueries.Object,
            _scoreGenerator.Object);
        }

        [Fact]
        public async Task SimulateAsync_NoMatches_ReturnsNull()
        {
            // Arrange
            _matchQueries.Setup(m => m.GetMatchScheduleAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Domain.Entities.Match>());

            //Act
            var result = await _service.SimulateAsync(1);

            //Assert
            Assert.Empty(result);
            _matchResultQueries.Verify(r => r.InsertMatchResultsAsync(It.IsAny<List<MatchResult>>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task SimulateAsync_DuplicateTeamInRound_Throws()
        {
            // Team 1 appears twice (matches: 1 vs 2 and 1 vs 3)
            var matches = new List<Match>
            {
                NewMatch(1, 1, 2, 1),
                NewMatch(2, 1, 3, 1)
            };

            _matchQueries
                .Setup(m => m.GetMatchScheduleAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(matches);

            _teamStatusQueries
                .Setup(t => t.GetTeamStatusesAsync(It.IsAny<List<int>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<TeamStatus>());


            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.SimulateAsync(1));

            Assert.Contains("appears", ex.Message);
            _scoreGenerator.Verify(g => g.Generate(It.IsAny<Team>(), It.IsAny<Team>()), Times.Never);
        }
        [Fact]
        public async Task SimulateAsync_NullHomeTeam_Throws()
        {
            var matches = new List<Match>
            {
                new Match
                {
                    Id = 1,
                    HomeTeamId = 10,
                    HomeTeam = null, // trigger
                    AwayTeamId = 20,
                    AwayTeam = new Team { Id = 20, Name = "Away", Strength = 5 },
                    Round = 2,
                    IsPlayed = false
                }
            };

            _matchQueries
                .Setup(m => m.GetMatchScheduleAsync(2, It.IsAny<CancellationToken>()))
                .ReturnsAsync(matches);

            _teamStatusQueries
                .Setup(t => t.GetTeamStatusesAsync(It.IsAny<List<int>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<TeamStatus>());

            await Assert.ThrowsAsync<InvalidOperationException>(() => _service.SimulateAsync(2));

            _scoreGenerator.Verify(g => g.Generate(It.IsAny<Team>(), It.IsAny<Team>()), Times.Never);
        }

        [Fact]
        public async Task SimulateAsync_NullAwayTeam_Throws()
        {
            var matches = new List<Match>
            {
                new Match
                {
                    Id = 1,
                    HomeTeamId = 10,
                    HomeTeam = new Team { Id = 10, Name = "Home", Strength = 5 },
                    AwayTeamId = 20,
                    AwayTeam = null,
                    Round = 3,
                    IsPlayed = false
                }
            };

            _matchQueries
                .Setup(m => m.GetMatchScheduleAsync(3, It.IsAny<CancellationToken>()))
                .ReturnsAsync(matches);

            _teamStatusQueries
                .Setup(t => t.GetTeamStatusesAsync(It.IsAny<List<int>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<TeamStatus>());

            await Assert.ThrowsAsync<InvalidOperationException>(() => _service.SimulateAsync(3));

            _scoreGenerator.Verify(g => g.Generate(It.IsAny<Team>(), It.IsAny<Team>()), Times.Never);
        }

        [Fact]
        public async Task SimulateAsync_ProcessesUnplayedMatches_GeneratesResultsAndPersists()
        {
            var matches = new List<Match>
            {
                NewMatch(1, 1, 2, 1),
                NewMatch(2, 3, 4, 1)
            };

            _matchQueries
                .Setup(m => m.GetMatchScheduleAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(matches);

            var existingStatuses = new List<TeamStatus>();
            _teamStatusQueries
                .Setup(t => t.GetTeamStatusesAsync(It.IsAny<List<int>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingStatuses);

            // Score generator returns deterministic goals
            _scoreGenerator
                .SetupSequence(g => g.Generate(It.IsAny<Team>(), It.IsAny<Team>()))
                .Returns((1, 0)) // match 1
                .Returns((2, 2)); // match 2 draw

            var insertedStatuses = new List<TeamStatus>();
            _teamStatusQueries
                .Setup(t => t.InsetTeamStatusAsync(It.IsAny<List<TeamStatus>>(), It.IsAny<CancellationToken>()))
                .Callback<List<TeamStatus>, CancellationToken>((list, _) => insertedStatuses.AddRange(list))
                .Returns(Task.CompletedTask);

            var updateCalls = new List<List<TeamStatus>>();
            _teamStatusQueries.Setup(t => t.UpdateTeamStatusAsync(It.IsAny<List<TeamStatus>>(), It.IsAny<CancellationToken>()))
                .Callback<List<TeamStatus>, CancellationToken>((list, _) => updateCalls.Add(list))
                .Returns(Task.CompletedTask);

            List<MatchResult>? insertedMatchResults = null;
            _matchResultQueries
                .Setup(r => r.InsertMatchResultsAsync(It.IsAny<List<MatchResult>>(), It.IsAny<CancellationToken>()))
                .Callback<List<MatchResult>, CancellationToken>((list, _) => insertedMatchResults = list)
                .Returns(Task.CompletedTask);

            // Act
            var dtos = await _service.SimulateAsync(1);

            // DTO assertions
            Assert.Equal(2, dtos.Count);
            Assert.Contains(dtos, d => d.Home == "Team 1" && d.Away == "Team 2" && d.HomeScore == 1 && d.AwayScore == 0);
            Assert.Contains(dtos, d => d.Home == "Team 3" && d.Away == "Team 4" && d.HomeScore == 2 && d.AwayScore == 2);

            // Match flags
            Assert.All(matches, m => Assert.True(m.IsPlayed));

            // Match results persisted once with 2 results
            Assert.NotNull(insertedMatchResults);
            Assert.Equal(2, insertedMatchResults!.Count);
            _matchResultQueries.Verify(r => r.InsertMatchResultsAsync(It.IsAny<List<MatchResult>>(), It.IsAny<CancellationToken>()), Times.Once);
            _matchQueries.Verify(m => m.UpdateMatchesAsync(matches, It.IsAny<CancellationToken>()), Times.Once);

            // Four statuses created (no pre-existing)
            Assert.Equal(4, insertedStatuses.Count);
            _teamStatusQueries.Verify(t => t.InsetTeamStatusAsync(It.IsAny<List<TeamStatus>>(), It.IsAny<CancellationToken>()), Times.Exactly(4));

            // Per match two status update calls
            Assert.Equal(2, updateCalls.Count);
            _teamStatusQueries.Verify(t => t.UpdateTeamStatusAsync(It.IsAny<List<TeamStatus>>(), It.IsAny<CancellationToken>()), Times.Exactly(2));

            // Validate cumulative stats
            var s1 = existingStatuses.Single(s => s.TeamId == 1);
            var s2 = existingStatuses.Single(s => s.TeamId == 2);
            var s3 = existingStatuses.Single(s => s.TeamId == 3);
            var s4 = existingStatuses.Single(s => s.TeamId == 4);

            Assert.Equal((1, 1, 0, 0, 1, 0, 3), (s1.Played, s1.Wins, s1.Draws, s1.Losses, s1.GoalsFor, s1.GoalsAgainst, s1.Points));
            Assert.Equal((1, 0, 0, 1, 0, 1, 0), (s2.Played, s2.Wins, s2.Draws, s2.Losses, s2.GoalsFor, s2.GoalsAgainst, s2.Points));

            Assert.Equal((1, 0, 1, 0, 2, 2, 1), (s3.Played, s3.Wins, s3.Draws, s3.Losses, s3.GoalsFor, s3.GoalsAgainst, s3.Points));
            Assert.Equal((1, 0, 1, 0, 2, 2, 1), (s4.Played, s4.Wins, s4.Draws, s4.Losses, s4.GoalsFor, s4.GoalsAgainst, s4.Points));
        }

        [Fact]
        public async Task SimulateAsync_ExistingStatuses_ReusesWithoutInsert()
        {
            var matches = new List<Match>
            {
                NewMatch(10, 11, 12, 2)
            };

            var existing = new List<TeamStatus>
            {
                new TeamStatus { TeamId = 11, Played = 5, Wins=3, Draws=1, Losses=1, GoalsFor=9, GoalsAgainst=4, Points=10 },
                new TeamStatus { TeamId = 12, Played = 5, Wins=2, Draws=2, Losses=1, GoalsFor=7, GoalsAgainst=5, Points=8 }
            };

            _matchQueries.Setup(m => m.GetMatchScheduleAsync(2, It.IsAny<CancellationToken>()))
                .ReturnsAsync(matches);

            _teamStatusQueries.Setup(t => t.GetTeamStatusesAsync(It.IsAny<List<int>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(existing);

            _scoreGenerator.Setup(g => g.Generate(It.IsAny<Team>(), It.IsAny<Team>()))
                .Returns((3, 2));

            List<MatchResult>? persisted = null;
            _matchResultQueries.Setup(r => r.InsertMatchResultsAsync(It.IsAny<List<MatchResult>>(), It.IsAny<CancellationToken>()))
                .Callback<List<MatchResult>, CancellationToken>((list, _) => persisted = list)
                .Returns(Task.CompletedTask);

            var dtos = await _service.SimulateAsync(2);

            Assert.Single(dtos);
            _teamStatusQueries.Verify(t => t.InsetTeamStatusAsync(It.IsAny<List<TeamStatus>>(), It.IsAny<CancellationToken>()), Times.Never);
            _teamStatusQueries.Verify(t => t.UpdateTeamStatusAsync(It.Is<List<TeamStatus>>(l => l.Count == 2), It.IsAny<CancellationToken>()), Times.Once);

            var home = existing.Single(s => s.TeamId == 11);
            var away = existing.Single(s => s.TeamId == 12);

            Assert.Equal(6, home.Played);
            Assert.Equal(4, home.Wins);
            Assert.Equal(12, home.GoalsFor);
            Assert.Equal(6, home.GoalsAgainst);
            Assert.Equal(13, home.Points);

            Assert.Equal(6, away.Played);
            Assert.Equal(2, away.Wins);
            Assert.Equal(2, away.Draws);
            Assert.Equal(2, away.Losses);
            Assert.Equal(9, away.GoalsFor);
            Assert.Equal(8, away.GoalsAgainst);
            Assert.Equal(8, away.Points);

            Assert.NotNull(persisted);
            Assert.Single(persisted!);
        }

        [Fact]
        public async Task SimulateAsync_SkipsAlreadyPlayedMatch()
        {
            var played = NewMatch(1, 1, 2, 3);
            played.IsPlayed = true;
            played.MatchResult = new MatchResult { MatchId = 1, HomeGoals = 5, AwayGoals = 5 };

            var unplayed = NewMatch(2, 3, 4, 3);

            var matches = new List<Match> { played, unplayed };

            _matchQueries.Setup(m => m.GetMatchScheduleAsync(3, It.IsAny<CancellationToken>()))
                .ReturnsAsync(matches);

            _teamStatusQueries.Setup(t => t.GetTeamStatusesAsync(It.IsAny<List<int>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<TeamStatus>());

            _scoreGenerator.Setup(g => g.Generate(It.Is<Team>(t => t.Id == 3), It.Is<Team>(t => t.Id == 4)))
                .Returns((2, 1));

            List<MatchResult>? persisted = null;
            _matchResultQueries.Setup(r => r.InsertMatchResultsAsync(It.IsAny<List<MatchResult>>(), It.IsAny<CancellationToken>()))
                .Callback<List<MatchResult>, CancellationToken>((list, _) => persisted = list)
                .Returns(Task.CompletedTask);

            var dtos = await _service.SimulateAsync(3);

            Assert.Single(dtos);
            Assert.True(unplayed.IsPlayed);
            Assert.True(played.IsPlayed);
            _scoreGenerator.Verify(g => g.Generate(It.IsAny<Team>(), It.IsAny<Team>()), Times.Once);
            Assert.NotNull(persisted);
            Assert.Single(persisted!);
            Assert.Equal(2, persisted![0].MatchId);
        }
        private static Match NewMatch(int id, int homeId, int awayId, int round)
        {
            return new Match
            {
                Id = id,
                HomeTeamId = homeId,
                HomeTeam = new Team { Id = homeId, Name = $"Team {homeId}", Strength = 8 },
                AwayTeamId = awayId,
                AwayTeam = new Team { Id = awayId, Name = $"Team {awayId}", Strength = 5 },
                Round = round,
                IsPlayed = false
            };
        }
    }
}
