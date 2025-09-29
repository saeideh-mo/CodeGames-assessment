using MiniSimulator.Domain.Entities;

namespace MiniSimulator.Application.QueryContracts
{
    /// <summary>
    /// Provides Contracts for querying and managing match results.
    /// </summary>
    public interface IMatchResultQueries
    {
        /// <summary>
        /// Inserts a collection of match results into the data store asynchronously.
        /// </summary>
        /// <param name="matchResults">The list of match results to insert.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task InsertMatchResultsAsync(List<MatchResult> matchResults, CancellationToken cancellationToken = default);
    }
}
