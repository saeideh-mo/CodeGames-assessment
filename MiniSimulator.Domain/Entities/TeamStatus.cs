namespace MiniSimulator.Domain.Entities
{
    /// <summary>
    /// Represents the current status of a team in a competition, including performance metrics such as matches played,
    /// wins, losses, and points.
    /// </summary>
    /// <remarks>This class provides a snapshot of a team's performance, including detailed statistics such as
    /// goals scored, goals conceded, and derived metrics like goal difference. It is typically used to track and
    /// display team standings in a league or tournament.</remarks>
    public class TeamStatus
    {
        /// <summary>
        /// Gets or sets the unique identifier for the entity.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier for the team.
        /// </summary>
        public int TeamId { get; set; }

        /// <summary>
        /// Gets or sets the team associated with the current entity.
        /// </summary>
        public Team? Team { get; set; }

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
        /// Gets or sets the total number of goals scored against the team.
        /// </summary>
        public int GoalsAgainst { get; set; }

        /// <summary>
        /// Gets the goal difference, calculated as the difference between goals scored and goals conceded.
        /// </summary>
        public int GoalDifference => GoalsFor - GoalsAgainst;

        /// <summary>
        /// Gets or sets the number of points.
        /// </summary>
        public int Points { get; set; }
    }
}
