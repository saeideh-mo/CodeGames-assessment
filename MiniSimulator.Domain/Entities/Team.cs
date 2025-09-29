namespace MiniSimulator.Domain.Entities
{
    /// <summary>
    /// Represents a sports team, including its identifying information, strength, and associated matches.
    /// </summary>
    /// <remarks>This class provides properties to store the team's details, such as its name, strength, and
    /// country,  as well as navigation properties for matches where the team is the home or away participant.  The <see
    /// cref="Status"/> property indicates the team's current status, if available.</remarks>
    public class Team
    {
        /// <summary>
        /// Gets or sets the unique identifier for the entity.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the team's name.
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Gets or sets the strength value of the entity.(0-10)
        /// </summary>
        public int Strength { get; set; }

        /// <summary>
        /// Gets or sets the name of the country of the teams.
        /// </summary>
        public string? Country { get; set; }

        /// <summary>
        /// Gets or sets the collection of matches where the current entity is the home team.
        /// </summary>
        public ICollection<Match> HomeMatches { get; set; } = new List<Match>();

        /// <summary>
        /// Gets or sets the collection of matches where the team is the away team.
        /// </summary>
        public ICollection<Match> AwayMatches { get; set; } = new List<Match>();

        /// <summary>
        /// Gets or sets the current status of the team.
        /// </summary>
        public TeamStatus? Status { get; set; }

    }
}
