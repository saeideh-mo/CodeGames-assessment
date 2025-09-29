namespace MiniSimulator.Application.Dtos
{
    /// <summary>
    /// Represents the details of a match, including the teams involved, the round number, and the match status.
    /// </summary>
    public class MatchDto
    {
        /// <summary>
        /// Gets or sets the home directory path for the user.
        /// </summary>
        public required string Home { get; set; }

        /// <summary>
        /// Gets or sets the value representing the "away" status or designation.
        /// </summary>
        public required string Away { get; set; }

        /// <summary>
        /// Gets or sets the current round number in the game or process.
        /// </summary>
        public int Round { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the match has been played.
        /// </summary>
        public bool IsMatchPlayed { get; set; }

    }
}
