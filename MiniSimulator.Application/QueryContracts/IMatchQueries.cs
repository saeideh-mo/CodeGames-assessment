using MiniSimulator.Domain.Entities;

namespace MiniSimulator.Application.QueryContracts
{
    /// <summary>
    /// Defines contracts for managing match data, including inserting, deleting, retrieving, and updating match
    /// information.
    /// </summary>
    public interface IMatchQueries
    {
        /// <summary>
        /// Asynchronously inserts a collection of match records into the data store.
        /// </summary>
        /// <param name="matches">A read-only list of <see cref="Match"/> objects to be inserted. The list must not be null or empty.</param>
        /// <param name="cancellation">An optional <see cref="CancellationToken"/> to observe while waiting for the operation to complete.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task InsertMatchAsync(IReadOnlyList<Match> matches, CancellationToken cancellation = default);

        /// <summary>
        /// Deletes match information from the data store asynchronously.
        /// </summary>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task DeleteMatchInfoAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Asynchronously retrieves the match schedule for a specified round.
        /// </summary>
        /// <param name="round">The round number for which to retrieve the match schedule. Must be a positive integer.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a list of <see cref="Match"/>
        /// objects representing the match schedule for the specified round.</returns>
        Task<List<Match>> GetMatchScheduleAsync(int round, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates the specified list of matches asynchronously.
        /// </summary>
        /// <param name="matches">A list of <see cref="Match"/> objects to be updated. Cannot be null.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task UpdateMatchesAsync(List<Match> matches, CancellationToken cancellationToken = default);

        /// <summary>
        /// Asynchronously retrieves the schedule of matches.
        /// </summary>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a list of <see cref="Match"/>
        /// objects representing the match schedule.</returns>
        Task<List<Match>> GetMatchScheduleAsync(CancellationToken cancellationToken = default);
    }
}
