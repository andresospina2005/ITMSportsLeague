using SportsLeague.Domain.Entities;

namespace SportsLeague.Domain.Interfaces.Repositories;

public interface IMatchLineupRepository : IGenericRepository<MatchLineup>
{
    Task<IEnumerable<MatchLineup>> GetByMatchAsync(int matchId);
    Task<int> GetStartersCountAsync(int matchId, int teamId);
    Task<MatchLineup?> GetByMatchAndPlayerAsync(int matchId, int playerId);
}
