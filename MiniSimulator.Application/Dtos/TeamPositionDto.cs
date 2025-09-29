namespace MiniSimulator.Application.Dtos
{
    /// <summary>
    /// Represents the position and performance statistics of a team in a league or tournament standings.
    /// </summary>
    public class TeamPositionDto
    {
        /// <summary>
        /// Gets or sets the current position within the sequence.
        /// </summary>
        public int Position { get; set; }

        /// <summary>
        /// Gets or sets the name of the team.
        /// </summary>
        public required string Team { get; set; }

        /// <summary>
        /// Gets or sets the number of times the item has been played.
        /// </summary>
        public int Played { get; set; }

        /// <summary>
        /// Gets or sets the number of wins achieved.
        /// </summary>
        public int Wins { get; set; }

        /// <summary>
        /// Gets or sets the number of games that ended in a draw.
        /// </summary>
        public int Draws { get; set; }

        /// <summary>
        /// Gets or sets the number of losses recorded.
        /// </summary>
        public int Losses { get; set; }

        /// <summary>
        /// Gets or sets the number of goals scored by the team.
        /// </summary>
        public int GoalsFor { get; set; }

        /// <summary>
        /// Gets or sets the total number of goals scored against the team or player.
        /// </summary>
        public int GoalsAgainst { get; set; }

        /// <summary>
        /// Gets or sets the goal difference, calculated as the difference between goals scored and goals conceded.
        /// </summary>
        public int GoalDifference { get; set; }

        /// <summary>
        /// Gets or sets the number of points.
        /// </summary>
        public int Points { get; set; }
    }
}
