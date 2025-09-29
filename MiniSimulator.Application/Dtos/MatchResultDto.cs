namespace MiniSimulator.Application.Dtos
{
    /// <summary>
    /// Represents the result of a match, including the teams, round, and scores.
    /// </summary>
    public class MatchResultDto
    {
        /// <summary>
        /// Gets or sets the home's name.
        /// </summary>
        public required string Home { get; set; }

        /// <summary>
        /// Gets or sets the Away's name.
        /// </summary>
        public required string Away { get; set; }

        /// <summary>
        /// Gets or sets the current round number in the game.
        /// </summary>
        public int Round { get; set; }

        /// <summary>
        /// Gets or sets the score of the home team.
        /// </summary>
        public int HomeScore { get; set; }

        /// <summary>
        /// Gets or sets the score of the away team.
        /// </summary>
        public int AwayScore { get; set; }
    }
}
