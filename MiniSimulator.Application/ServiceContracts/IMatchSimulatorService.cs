using MiniSimulator.Application.Dtos;

namespace MiniSimulator.Application.ServiceContracts
{
    /// <summary>
    /// Defines a service contract for simulating matches in a sports tournament or competition.
    /// </summary>
    public interface IMatchSimulatorService
    {
        /// <summary>
        /// Simulates matches for the specified round and returns the results.
        /// </summary>
        /// <param name="round">The round number for which to simulate matches. Must be a positive integer.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a list of <see
        /// cref="MatchResultDto"/> objects representing the results of the simulated matches.</returns>
         Task<List<MatchResultDto>>SimulateAsync(int round, CancellationToken cancellationToken = default);
    }
}
