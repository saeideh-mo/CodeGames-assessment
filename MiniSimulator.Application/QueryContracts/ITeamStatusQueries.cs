using MiniSimulator.Domain.Entities;

namespace MiniSimulator.Application.QueryContracts
{
    /// <summary>
    /// Defines contracts for querying and managing team status information.
    /// </summary>
    public interface ITeamStatusQueries
    {
        /// <summary>
        /// Retrieves the statuses of the specified teams asynchronously.
        /// </summary>
        /// <param name="teams">A list of team IDs for which to retrieve statuses. Cannot be null or empty.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests./param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a list of <see
        /// cref="TeamStatus"/> objects representing the statuses of the specified teams.</returns>
        Task<List<TeamStatus>> GetTeamStatusesAsync(List<int> teams, CancellationToken cancellationToken = default);

        /// <summary>
        /// Asynchronously retrieves the current statuses of all teams.
        /// </summary>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a list of <see
        /// cref="TeamStatus"/> objects, each representing the current status of a team. The list will be empty if no
        /// team statuses are available.</returns>
        Task<List<TeamStatus>> GetTeamStatusesAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Inserts the status of multiple teams asynchronously in the data store.
        /// </summary>
        /// <param name="teamStatuses">A list of <see cref="TeamStatus"/> objects representing the statuses to be inserted. Cannot be
        /// null or empty.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task InsetTeamStatusAsync(List<TeamStatus> teamStatuses, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates the statuses of multiple teams asynchronously in the data store.
        /// </summary>
        /// <param name="teamStatuses">  list of <see cref="TeamStatus"/> objects representing the statuses to be updated. Cannot be
        /// null or empty.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task UpdateTeamStatusAsync(List<TeamStatus> teamStatuses, CancellationToken cancellationToken = default);
    }
}
