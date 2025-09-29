using MiniSimulator.Application.Dtos;

namespace MiniSimulator.Application.ServiceContracts
{
    /// <summary>
    /// Defines a service contract for scheduling and creating match rounds.
    /// </summary>
    public interface IMatchSchedulerService
    {
        /// <summary>
        /// Creates and returns a list of matches representing the rounds for a tournament or competition.
        /// </summary>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a list of <see cref="MatchDto"/>
        /// objects, each representing a match in the generated rounds. The list will be empty if no rounds are created.</returns>
        Task<List<MatchDto>> CreateRoundsAsync(CancellationToken cancellationToken = default);
    }
}
