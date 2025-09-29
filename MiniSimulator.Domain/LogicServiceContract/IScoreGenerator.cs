using MiniSimulator.Domain.Entities;

namespace MiniSimulator.Domain.LogicServiceContract
{
    /// <summary>
    /// Defines a contract for generating scores for a match between two teams.
    /// </summary>
    public interface IScoreGenerator
    {
        /// <summary>
        /// Generates the number of goals scored by the home and away teams in a match.
        /// </summary>
        /// <param name="home">The home team participating in the match. Cannot be null.</param>
        /// <param name="away">The away team participating in the match. Cannot be null.</param>
        /// <returns>A tuple containing the number of goals scored by the home team and the away team, respectively.</returns>
        (int HomeGoals, int AwayGoals) Generate(Team home, Team away);
    }
}
