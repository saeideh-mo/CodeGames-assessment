using MiniSimulator.Domain.Entities;

namespace MiniSimulator.Domain.LogicServiceContract
{
    /// <summary>
    /// Defines contracts to resolve ties between teams based on head-to-head match results.
    public interface ITieBreakerService
    {
        /// <summary>
        /// Resolves ties between teams based on head-to-head match results.
        /// </summary>
        /// <remarks>This method assumes that the input list <paramref name="sortedTeams"/> is already
        /// sorted by overall standings. Only teams with tied standings are evaluated using head-to-head results. If no
        /// head-to-head matches exist  between tied teams, their relative order remains unchanged.</remarks>
        /// <param name="sortedTeams">A list of teams, pre-sorted by their overall standings, that may contain ties.</param>
        /// <param name="allMatches">A list of all matches played, used to determine head-to-head results between tied teams.</param>
        /// <returns>A list of teams with ties resolved based on head-to-head results. The order of teams is adjusted  only for
        /// those involved in ties; other teams retain their original positions.</returns>
        List<TeamStatus> ApplyHeadToHead(List<TeamStatus> sortedTeams, List<Match> allMatches);
    }
}
