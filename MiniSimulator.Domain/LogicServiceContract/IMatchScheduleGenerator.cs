using MiniSimulator.Domain.Entities;

namespace MiniSimulator.Domain.LogicServiceContract
{
    /// <summary>
    /// Defines a contract for generating a match schedule for a given list of teams.
    /// </summary>
    public interface IMatchScheduleGenerator
    {
        /// <summary>
        /// Generates a schedule of matches for the given list of teams.
        /// </summary>
        /// <param name="teams">The list of teams to include in the schedule. Each team must be unique.</param>
        /// <returns>A list of <see cref="Match"/> objects representing the generated schedule. The list will be empty if no
        /// teams are provided.</returns>
        List<Match> GenerateSchedule(List<Team> teams);
    }
}
