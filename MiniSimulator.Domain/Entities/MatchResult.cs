namespace MiniSimulator.Domain.Entities
{
    /// <summary>
    /// Represents the result of a match, including the associated match details and the scores for both teams.
    /// </summary>
    /// <remarks>This class provides information about a specific match result, including the match
    /// identifier,  the associated match details, and the number of goals scored by the home and away teams.</remarks>
    public class MatchResult
    {
        /// <summary>
        /// Gets or sets the unique identifier for the entity.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier for the match.
        /// </summary>
        public int MatchId { get; set; }

        /// <summary>
        /// Gets or sets the match associated with the current operation.
        /// </summary>
        public Match? Match { get; set; }

        /// <summary>
        /// Gets or sets the number of goals scored by the home team.
        /// </summary>
        public int HomeGoals { get; set; }

        /// <summary>
        /// Gets or sets the number of goals scored by the away team.
        /// </summary>
        public int AwayGoals { get; set; }
    }
}
