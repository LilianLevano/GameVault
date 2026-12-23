using GameVault.Models;

namespace GameVault.Api.Services.Rawg
{
    /// <summary>
    /// Calls the RAWG API
    /// </summary>
    public interface IRawgService
    {
        Task<RawgListResponse<RawgGame>> SearchGamesAsync(GameSearchRequest request, CancellationToken cancellationToken);

        Task<RawgGame?> GetGameAsync(int id, CancellationToken cancellationToken);

        Task<List<RawgGame>> GetAdditionsAsync(int gameId, CancellationToken cancellationToken);
    }
}
