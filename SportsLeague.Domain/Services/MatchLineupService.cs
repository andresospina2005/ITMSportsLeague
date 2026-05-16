using Microsoft.Extensions.Logging;
using SportsLeague.Domain.Entities;
using SportsLeague.Domain.Enums;
using SportsLeague.Domain.Helpers;
using SportsLeague.Domain.Interfaces.Repositories;
using SportsLeague.Domain.Interfaces.Services;

namespace SportsLeague.Domain.Services;

public class MatchLineupService : IMatchLineupService
{
    private readonly IMatchLineupRepository _matchLineupRepository;
    private readonly MatchValidationHelper _validationHelper;
    private readonly ILogger<MatchLineupService> _logger;

    public MatchLineupService(
        IMatchLineupRepository matchLineupRepository,
        MatchValidationHelper validationHelper,
        ILogger<MatchLineupService> logger)
    {
        _matchLineupRepository = matchLineupRepository;
        _validationHelper = validationHelper;
        _logger = logger;
    }

    public async Task<MatchLineup> RegisterLineupAsync(int matchId, MatchLineup lineup)
    {
        // V1: El partido debe existir
        var match = await _validationHelper.ValidateMatchExistsAsync(matchId);
        
        // V2, V3: Validar que el jugador existe y pertenece a uno de los equipos
        var player = await _validationHelper.ValidatePlayerInMatchAsync(lineup.PlayerId, match);

        // V6: El partido debe estar en estado Scheduled
        if (match.Status != MatchStatus.Scheduled)
        {
            throw new InvalidOperationException("Solo se pueden registrar alineaciones en partidos Scheduled");
        }

        // V4: El jugador no puede estar registrado dos veces en la misma alineación
        var existing = await _matchLineupRepository.GetByMatchAndPlayerAsync(matchId, lineup.PlayerId);
        if (existing != null)
        {
            throw new InvalidOperationException("El jugador ya está registrado en la alineación de este partido");
        }

        // V5: Máximo 11 titulares por equipo por partido
        if (lineup.IsStarter)
        {
            int startersCount = await _matchLineupRepository.GetStartersCountAsync(matchId, player.TeamId);
            if (startersCount >= 11)
            {
                throw new InvalidOperationException("El equipo ya tiene 11 titulares registrados en este partido");
            }
        }

        lineup.MatchId = matchId;

        _logger.LogInformation("Registering player {PlayerId} in lineup for match {MatchId} (Starter: {IsStarter}, Position: {Position})",
            lineup.PlayerId, matchId, lineup.IsStarter, lineup.Position);

        return await _matchLineupRepository.CreateAsync(lineup);
    }

    public async Task<IEnumerable<MatchLineup>> GetLineupByMatchAsync(int matchId)
    {
        return await _matchLineupRepository.GetByMatchAsync(matchId);
    }

    public async Task<IEnumerable<MatchLineup>> GetLineupByMatchAndTeamAsync(int matchId, int teamId)
    {
        var lineups = await _matchLineupRepository.GetByMatchAsync(matchId);
        return lineups.Where(ml => ml.Player.TeamId == teamId);
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _matchLineupRepository.GetByIdAsync(id);
        if (existing == null)
            throw new KeyNotFoundException($"No se encontró el registro de alineación con ID {id}");

        // Opcional: Validar que el partido siga en Scheduled para permitir borrar
        // Por ahora seguimos la instrucción básica de implementar la funcionalidad

        _logger.LogInformation("Deleting lineup record with ID: {LineupId}", id);
        await _matchLineupRepository.DeleteAsync(id);
    }
}
