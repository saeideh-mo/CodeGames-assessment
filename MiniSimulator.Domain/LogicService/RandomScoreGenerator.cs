using MiniSimulator.Domain.Entities;
using MiniSimulator.Domain.LogicServiceContract;

namespace MiniSimulator.Domain.LogicService
{
    /// <summary>
    /// Generates random scores for a match between two teams based on their relative strengths.
    /// </summary>
    public class RandomScoreGenerator : IScoreGenerator
    {
        private readonly IRandomNumberGenerator _randomNumberGenerator;
        public RandomScoreGenerator(IRandomNumberGenerator randomNumberGenerator)
        {
            _randomNumberGenerator = randomNumberGenerator;
        }

        /// <inheritdoc/>
        public (int HomeGoals, int AwayGoals) Generate(Team home, Team away)
        {
            int homeGoals = SimulateGoals(home.Strength, away.Strength);
            int awayGoals = SimulateGoals(away.Strength, home.Strength);
            return (homeGoals, awayGoals);
        }

        private int SimulateGoals(int attackStrength, int opponentStrength)
        {
            // Normalize both strengths (1–10)
            double attackFactor = attackStrength / 10.0;
            double defenseFactor = opponentStrength / 10.0;
            // expected goals ~ attack - defense influence
            double expectedGoals = 2.0 * attackFactor * (1.0 - defenseFactor * 0.5);
            // randomize around expected goals
            double goals = _randomNumberGenerator.NextDouble() * (expectedGoals + 1);
            return (int)Math.Round(goals);

        }
    }
}
