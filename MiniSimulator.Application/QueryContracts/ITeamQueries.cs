using MiniSimulator.Domain.Entities;

namespace MiniSimulator.Application.QueryContracts
{
    /// <summary>
    /// Defines a contract for querying team-related data.
    /// </summary>
    public interface ITeamQueries
    {
        Task<List<Team>> GetAllTeamsAsync(CancellationToken cancellation = default);
    }
}
