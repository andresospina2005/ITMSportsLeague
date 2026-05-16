using Microsoft.EntityFrameworkCore;
using SportsLeague.DataAccess.Context;
using SportsLeague.Domain.Entities;
using SportsLeague.Domain.Interfaces.Repositories;

namespace SportsLeague.DataAccess.Repositories;

public class MatchLineupRepository : GenericRepository<MatchLineup>, IMatchLineupRepository
{
    public MatchLineupRepository(LeagueDbContext context) : base(context)
    {
    }

    public async Task<MatchLineup> CreateAsync(MatchLineup entity)
    {
        entity.CreatedAt = DateTime.UtcNow;
        entity.UpdatedAt = null;
        
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();

        // Buscamos el registro recién creado con sus relaciones
        var result = await _dbSet
            .Include(ml => ml.Player)
            .ThenInclude(p => p.Team)
            .FirstOrDefaultAsync(ml => ml.Id == entity.Id);

        return result ?? entity; // Si por alguna razón falla el Include, devolvemos la entidad básica
    }

    public async Task<IEnumerable<MatchLineup>> GetByMatchAsync(int matchId)
    {
        return await _dbSet
            .Include(ml => ml.Player)
            .ThenInclude(p => p.Team)
            .Where(ml => ml.MatchId == matchId)
            .ToListAsync();
    }

    public async Task<int> GetStartersCountAsync(int matchId, int teamId)
    {
        return await _dbSet
            .Include(ml => ml.Player)
            .CountAsync(ml => ml.MatchId == matchId && 
                             ml.Player.TeamId == teamId && 
                             ml.IsStarter);
    }

    public async Task<MatchLineup?> GetByMatchAndPlayerAsync(int matchId, int playerId)
    {
        return await _dbSet
            .FirstOrDefaultAsync(ml => ml.MatchId == matchId && ml.PlayerId == playerId);
    }
}
