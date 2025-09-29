namespace MiniSimulator.Domain.Entities
{
    /// <summary>
    /// Represents a match between two teams, including details such as the teams involved, the round,  and the match
    /// result.
    /// </summary>
    /// <remarks>A match consists of a home team and an away team, identified by their respective team IDs. 
    /// The match may or may not have been played, as indicated by the <see cref="IsPlayed"/> property.  If the match
    /// has been played, the result is stored in the <see cref="MatchResult"/> property.</remarks>
    public class Match
    {
        /// <summary>
        /// Gets or sets the unique identifier for the entity.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the home team.
        /// </summary>
        public int HomeTeamId { get; set; }

        /// <summary>
        /// Gets or sets the home team participating in the match.
        /// </summary>
        public Team? HomeTeam { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the away team.
        /// </summary>
        public int AwayTeamId { get; set; }

        /// <summary>
        /// Gets or sets the team designated as the away team in the match.
        /// </summary>
        public Team? AwayTeam { get; set; }

        /// <summary>
        /// Gets or sets the current round number in the game.
        /// </summary>
        public int Round { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the item has been played.
        /// </summary>
        public bool IsPlayed { get; set; }

        /// <summary>
        /// Gets or sets the result of the match, including details about the outcome and any associated data.
        /// </summary>
        public MatchResult? MatchResult { get; set; }
    }
}
