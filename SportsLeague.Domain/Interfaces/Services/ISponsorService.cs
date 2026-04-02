using SportsLeague.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SportsLeague.Domain.Interfaces.Services
{
    public interface ISponsorService
    {
        // Sponsor CRUD
        Task<IEnumerable<Sponsor>> GetAllAsync();
        Task<Sponsor?> GetByIdAsync(int id);
        Task<Sponsor> CreateAsync(Sponsor sponsor);
        Task UpdateAsync(int id, Sponsor sponsor);
        Task DeleteAsync(int id);

        // N:N Relationship
        Task AddTournamentAsync(int sponsorId, int tournamentId, decimal contractAmount);
        Task RemoveTournamentAsync(int sponsorId, int tournamentId);
        Task<IEnumerable<Tournament>> GetTournamentsBySponsorAsync(int sponsorId);
    }
}
