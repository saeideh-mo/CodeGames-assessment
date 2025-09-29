using Microsoft.AspNetCore.Mvc;
using MiniSimulator.Application.Dtos;
using MiniSimulator.Application.ServiceContracts;

namespace MiniSimulator.WebApi.Controllers
{
    /// <summary>
    /// Provides endpoints for scheduling matches in a tournament or competition.
    /// </summary>
    [ApiController]
    public class MatchSchedulerController : ControllerBase
    {
        private readonly IMatchSchedulerService _matchSchedulerService;
        public MatchSchedulerController(IMatchSchedulerService matchSchedulerService)
        {
            _matchSchedulerService = matchSchedulerService;
        }

        /// <summary>
        /// Schedules matches by generating rounds and returns the scheduled matches.
        /// </summary>
        /// <remarks>This method invokes the match scheduling service to create rounds of matches. The
        /// returned list contains the details of the scheduled matches. If no matches are scheduled, the list will be
        /// empty.</remarks>
        /// <param name="cancellationToken">A token to monitor for cancellation requests. The operation will terminate early if the token is canceled.</param>
        /// <returns>A list of <see cref="MatchDto"/> objects representing the scheduled matches.</returns>
        [HttpGet("api/matchScheduler/schedule")]
        public async Task<List<MatchDto>> ScheduleMatchesAsync(CancellationToken cancellationToken = default)
        {
            return await _matchSchedulerService.CreateRoundsAsync(cancellationToken);
        }
    }
}
