using Microsoft.AspNetCore.Mvc;
using MiniSimulator.Application.Dtos;
using MiniSimulator.Application.ServiceContracts;

namespace MiniSimulator.WebApi.Controllers
{
    /// <summary>
    /// Provides endpoints for simulating matches using the match simulation service.
    /// </summary>
    /// <remarks>This controller is responsible for handling HTTP requests related to match simulation.  It
    /// interacts with the <see cref="IMatchSimulatorService"/> to perform the simulation logic.</remarks>
    [ApiController]
    public class MatchSimulatorController : ControllerBase
    {
        private readonly IMatchSimulatorService _matchSimulatorService;
        public MatchSimulatorController(IMatchSimulatorService matchSimulatorService)
        {
            _matchSimulatorService = matchSimulatorService;
        }

        /// <summary>
        /// Simulates a match for the specified round and returns the results.
        /// </summary>
        /// <remarks>This method asynchronously simulates a match for the given round using the underlying
        /// match simulation service. The results include details about the simulated match outcomes.</remarks>
        /// <param name="round">The round number for which the match simulation is performed.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests. The default value is <see cref="CancellationToken.None"/>.</param>
        /// <returns>A list of <see cref="MatchResultDto"/> objects representing the results of the simulated match.</returns>
        [HttpGet("api/matchSimulator/simulate")]
        public async Task<List<MatchResultDto>> SimulateMatchAsync(int round, CancellationToken cancellationToken = default)
        {
           return await _matchSimulatorService.SimulateAsync(round, cancellationToken);
        }
    }
}
