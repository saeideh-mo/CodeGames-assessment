using MiniSimulator.Domain.Entities;
using MiniSimulator.Domain.LogicService;
using MiniSimulator.Domain.LogicServiceContract;
using Moq;

namespace MiniSimulator.Domain.Tests.LogicService
{
    public class RandomScoreGeneratorTest
    {
        private readonly Mock<IRandomNumberGenerator> _numberGenerator;
        private readonly RandomScoreGenerator _scoreGenerator;

        public RandomScoreGeneratorTest()
        {
            _numberGenerator = new Mock<IRandomNumberGenerator>();
            _scoreGenerator = new RandomScoreGenerator(_numberGenerator.Object);
        }

        [Fact]
        public void Generate_ReturnsExpectedGoals_ForDeterministicRandom()
        {
            // Arrange
            // First value -> home goals, second -> away goals
            _numberGenerator.SetupSequence(r => r.NextDouble())
                .Returns(0.3) // home
                .Returns(0.7); // away

            var home = new Team { Id = 1, Name = "Home", Strength = 8 };
            var away = new Team { Id = 2, Name = "Away", Strength = 4 };

            // Hand calculated:
            // Home: attack=8 vs 4 => expectedGoals=1.28, (expected+1)=2.28, 0.3*2.28=0.684 -> Round = 1
            // Away: attack=4 vs 8 => expectedGoals=0.48, (expected+1)=1.48, 0.7*1.48=1.036 -> Round = 1
            // Act
            var (homeGoals, awayGoals) = _scoreGenerator.Generate(home, away);

            // Assert
            Assert.Equal(1, homeGoals);
            Assert.Equal(1, awayGoals);
            _numberGenerator.Verify(r => r.NextDouble(), Times.Exactly(2));
        }

        [Fact]
        public void Generate_MaxAttackVsMinDefenseWithRandomOne_ReturnsThreeGoals()
        {
            // Arrange
            _numberGenerator.SetupSequence(r => r.NextDouble())
               .Returns(1.0) // home
               .Returns(1.0); // away

            var strong = new Team { Id = 1, Name = "Strong", Strength = 10 };
            var weak = new Team { Id = 2, Name = "Weak", Strength = 0 };

            // expectedGoals (10 vs 0) = 2, (expected+1)=3, rnd=1 -> 3
            // reverse (0 vs 10): expected=0, (expected+1)=1, rnd=1 -> 1
            // Act
            var (homeGoals, awayGoals) = _scoreGenerator.Generate(strong, weak);

            // Assert
            Assert.Equal(3, homeGoals);
            Assert.Equal(1, awayGoals);
        }

        [Fact]
        public void Generate_ResultsAreWithinExpectedBounds()
        {
            // Arrange
            _numberGenerator.SetupSequence(r => r.NextDouble())
               .Returns(0.0) // home
               .Returns(0.49); // away // produce low values -> should not exceed 0

            var teamA = new Team { Id = 1, Name = "A" };
            var teamB = new Team { Id = 2, Name = "B" };

            // Act
            var (homeGoals, awayGoals) = _scoreGenerator.Generate(teamA, teamB);

            // Assert
            Assert.InRange(homeGoals, 0, 3);
            Assert.InRange(awayGoals, 0, 3);
        }
    }
}
