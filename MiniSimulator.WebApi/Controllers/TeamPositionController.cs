using Microsoft.AspNetCore.Mvc;
using MiniSimulator.Application.Dtos;
using MiniSimulator.Application.ServiceContracts;

namespace MiniSimulator.WebApi.Controllers
{
    /// <summary>
    /// Provides endpoints for retrieving team position data.
    /// </summary>
    /// <remarks>This controller is responsible for handling HTTP requests related to team positions. It
    /// interacts with the <see cref="ITeamPositionCalculatorService"/> to calculate and return the positions of teams
    /// based on the application's business logic.</remarks>
    [ApiController]
    public class TeamPositionController : ControllerBase
    {
        private readonly ITeamPositionCalculatorService _teamPositionCalculatorService;
        public TeamPositionController(ITeamPositionCalculatorService teamPositionCalculatorService)
        {
            _teamPositionCalculatorService = teamPositionCalculatorService;
        }

        /// <summary>
        /// Retrieves a list of team positions asynchronously.
        /// </summary>
        /// <remarks>This method fetches the team positions by invoking the underlying calculation
        /// service.  The result is a collection of data transfer objects (DTOs) that describe the positions of
        /// teams.</remarks>
        /// <param name="cancellationToken">A token to monitor for cancellation requests. The default value is <see cref="CancellationToken.None"/>.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a list of  <see
        /// cref="TeamPositionDto"/> objects representing the calculated team positions.</returns>
        [HttpGet("api/teamPositions/positions")]
        public async Task<List<TeamPositionDto>> GetTeamPositionsAsync(CancellationToken cancellationToken = default)
        {
            return await _teamPositionCalculatorService.CalculateTeamPositionsAsync(cancellationToken);
        }
    }
}
