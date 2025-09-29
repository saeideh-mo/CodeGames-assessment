using MiniSimulator.Application.Dtos;

namespace MiniSimulator.Application.ServiceContracts
{
    /// <summary>
    /// Defines a service contract for calculating the positions of teams based on specific criteria.
    /// </summary>
    public interface ITeamPositionCalculatorService
    {
        /// <summary>
        /// Calculates the positions of teams based on their performance metrics.
        /// </summary>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a list of <see
        /// cref="TeamPositionDto"/> objects, each representing the calculated position of a team.</returns>
        Task<List<TeamPositionDto>> CalculateTeamPositionsAsync(CancellationToken cancellationToken = default);
    }
}
