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
            var game = await LoadGameAsync(id, cancellationToken);

            if(game is null)
            {
                return null;
            }

            return ToDto(game);
        }

        public async Task<List<DlcDto>?> GetDlcsAsync (int id, CancellationToken cancellationToken)
        {
            var game = await LoadGameAsync(id, cancellationToken);

            if(game is null)
            {
                return null;
            }

            return game.Dlcs.Select(dlc => toDto(dlc)).ToList();

        }

        /// <summary>
        /// Cache logic shared by the details and the DLC: returns the game with its DLC, or null if it does not exit on RAWG
        /// </summary>
        private async Task<Game?> LoadGameAsync(int id, CancellationToken cancellationToken)
        {
            var game = await db.Games.Include(g => g.Dlcs).FirstOrDefaultAsync(g => g.Id == id, cancellationToken);

            if(game is not null && game.FetchedAt > DateTime.UtcNow.AddDays(-_rawg.CacheDays))
            {
                logger.LogInformation("Game {GameId} served from the cache", id);
                return game;
            }

            RawgGame? rawgGame;
            List<RawgGame> additions = [];

            try
            {
                rawgGame = await rawgService.GetGameAsync(id, cancellationToken);

                if(rawgGame is not null)
                {
                    additions = await rawgService.GetAdditionsAsync(id, cancellationToken);
                }
            }
            catch (RawgUnavailableException)
            {
                // Nothing in the cache: the controller turns the exception into a 503
                if(game is null)
                {
                    throw;
                }

                logger.LogWarning("RAWG unavailable, game {GameId} served from an expired cache (fetched at {FetchedAt})", id, game.FetchedAt);
                return game;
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
            // Respects the MaxLength of the Game entity: SQL Server rejects longer values. A cut URL would not work, so it becomes null
            game.Name = rawgGame.Name.Length > 200 ? rawgGame.Name[..200] : rawgGame.Name;
            game.Description = rawgGame.DescriptionRaw;
            game.ImageUrl = rawgGame.BackgroundImage?.Length > 500 ? null : rawgGame.BackgroundImage;
            game.Released = rawgGame.Released;
            game.Rating = ToRating(rawgGame.Rating);
            game.Genres = rawgGame.Genres.Select(genre => genre.Name).ToList();
            game.FetchedAt = DateTime.UtcNow;

            await UpdateDlcsAsync(game, additions, cancellationToken);

            try
            {
                await db.SaveChangesAsync(cancellationToken);
            }
            catch(DbUpdateException ex)
            {
                logger.LogWarning(ex, "Game {GameId} could not be saved, reading it again from the cache", id);

                db.ChangeTracker.Clear();

                var gameRecheck = await db.Games.AsNoTracking().Include(g => g.Dlcs).FirstOrDefaultAsync(g => g.Id == id, cancellationToken);

                if(gameRecheck is null)
                {
                    throw;
                }

                return gameRecheck;
            }
       

            logger.LogInformation("Game {GameId} fetched from RAWG and saved in the cache", id);

            return game;

        }

        /// <summary>
        /// Replaces the DLC list of the game with the one from RAWG.
        /// Existing DLC rows are reused, because a DLC can belong to several games (different editions)
        /// </summary>
        private async Task UpdateDlcsAsync(Game game, List<RawgGame> additions, CancellationToken cancellationToken)
        {
            List<int> additionsIds = additions.Select( addition => addition.Id).ToList();

            var existingDlcs = await db.Dlcs
                .Where(d => additionsIds.Contains(d.Id))
                .ToListAsync(cancellationToken);

            var dlcs = new List<Dlc>();

            foreach (var addition in additions)
            {
                var dlc = existingDlcs.FirstOrDefault(d => d.Id == addition.Id);

                if(dlc is null)
                {
                    dlc = new Dlc { Id = addition.Id, Name = addition.Name };
                    db.Dlcs.Add(dlc);
                }

                // Respects the MaxLength of the Dlc entity. A cut URL would not work, so it becomes null
                dlc.Name = addition.Name.Length > 200 ? addition.Name[..200] : addition.Name;
                dlc.ImageUrl = addition.BackgroundImage?.Length > 500 ? null : addition.BackgroundImage;
                dlc.Released = addition.Released;

                dlcs.Add(dlc);

            }

            // EF compares the old and the new list: it adds and removes the links in GameDlcs, never the Dlc rows
            game.Dlcs = dlcs;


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

        private static DlcDto toDto(Dlc dlc) => new(
            dlc.Id,
            dlc.Name,
            dlc.ImageUrl,
            dlc.Released);

        // Details: everything comes from the Games table
        internal static GameDto ToDto(Game game) => new(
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
