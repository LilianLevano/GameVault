using GameVault.Api.Data;
using GameVault.Api.Options;
using GameVault.Api.Services.Rawg;
using GameVault.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace GameVault.Api.Services
{
    /// <summary>
    /// Game search and game details
    /// The search always calls RAWG; the details are cached in the Games table for RawgOptions.CacheDays.
    /// </summary>
    public class GameService(GameVaultDbContext db, IRawgService rawgService, IOptions<RawgOptions> rawgOptions, ILogger<GameService> logger)
    {
        private readonly RawgOptions _rawg = rawgOptions.Value;

        public async Task<PagedResult<GameDto>> SearchAsync(GameSearchRequest request, CancellationToken cancellationToken)
        {
            var response = await rawgService.SearchGamesAsync(request, cancellationToken);
            var games = response.Results.Select(rawgGame => ToDto(rawgGame)).ToList();

            return new PagedResult<GameDto>(games, response.Count, request.Page, request.PageSize);
        }

        public async Task<GameDto?> GetGameAsync(int id, CancellationToken cancellationToken)
        {
            var game = await db.Games.FirstOrDefaultAsync(g => g.Id == id, cancellationToken);

            if(game is not null && game.FetchedAt > DateTime.UtcNow.AddDays(-_rawg.CacheDays))
            {
                logger.LogInformation("Game {GameId} served from the cache", id);
                return ToDto(game);
            }

            RawgGame? rawgGame;

            try
            {
                rawgGame = await rawgService.GetGameAsync(id, cancellationToken);
            }
            catch (RawgUnavailableException)
            {
                // Nothing in the cache: the controller turns the exception into a 503
                if(game is null)
                {
                    throw;
                }

                logger.LogWarning("RAWG unavailable, game {GameId} served from an expired cache (fetched at {FetchedAt})", id, game.FetchedAt);
                return ToDto(game);
            }

            if(rawgGame is null)
            {
                return null;
            }

            if(game is null)
            {
                game = new Game { Id = id, Name = rawgGame.Name };
                db.Games.Add(game);
            }

            // Insert or update: the same fields are copied in both cases
            game.Name = rawgGame.Name;
            game.Description = rawgGame.DescriptionRaw;
            game.ImageUrl = rawgGame.BackgroundImage;
            game.Released = rawgGame.Released;
            game.Rating = ToRating(rawgGame.Rating);
            game.Genres = rawgGame.Genres.Select(genre => genre.Name).ToList();
            game.FetchedAt = DateTime.UtcNow;

            await db.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Game {GameId} fetched from RAWG and saved in the cache", id);

            return ToDto(game);

        }

        // Search results
        private static GameDto ToDto(RawgGame rawgGame) => new(
            rawgGame.Id,
            rawgGame.Name,
            Description: null,
            rawgGame.BackgroundImage,
            rawgGame.Released,
            ToRating(rawgGame.Rating),
            rawgGame.Genres.Select(genre => genre.Name).ToList());


        // Details: everything comes from the Games table
        private static GameDto ToDto(Game game) => new(
            game.Id,
            game.Name,
            game.Description,
            game.ImageUrl,
            game.Released,
            game.Rating,
            game.Genres);

        // RAWG sends 0 when nobody has rated the game: null is clearer for the app ("not rated yet")
        private static double? ToRating(double rating) => rating > 0 ? rating : null;
    }
}
