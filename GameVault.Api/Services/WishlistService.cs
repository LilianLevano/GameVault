using GameVault.Api.Data;
using GameVault.Models;
using Microsoft.EntityFrameworkCore;

namespace GameVault.Api.Services
{
    /// <summary>
    /// The wishlist of a user
    /// Every method reveives the user id from the token, so a user only reaches their own data
    /// </summary>
    public class WishlistService(GameVaultDbContext db, GameService gameService, ILogger<WishlistService> logger)
    {
        private static WishlistItemDto ToDto(WishlistItem item, GameDto game) => new(
            item.Id,
            game,
            item.AddedAt,
            item.UpdatedAt
            );

        public async Task<List<WishlistItemDto>> GetWishlistAsync(string userId, CancellationToken cancellationToken)
        {
            var items = await db.WishlistItems.AsNoTracking().Include(item => item.Game).Where(item => item.UserId == userId).OrderByDescending(item => item.AddedAt).ToListAsync(cancellationToken);

            return items.Select(item => ToDto(item, GameService.ToDto(item.Game) with { Description = null })).ToList();
        }

        public async Task<WishlistItemDto?> GetItemAsync(string userId, int id, CancellationToken cancellationToken)
        {
            var item = await db.WishlistItems.AsNoTracking().Include(item => item.Game).FirstOrDefaultAsync(item => item.Id == id && item.UserId == userId, cancellationToken);

            if(item is null)
            {
                return null;
            }

            return ToDto(item, GameService.ToDto(item.Game));
        }

        /// <summary>
        /// Returns null if the game does not exist on RAWG.
        /// Throws DuplicateLibraryItemException if the user already has the game in their library,
        /// DuplicateWishlistItemException if it is already on the wishlist,
        /// and lets RawgUnavailableException go through to the controller.
        /// </summary>
        public async Task<WishlistItemDto?> AddAsync(string userId, AddWishlistItemRequest request, CancellationToken cancellationToken)
        {
            var alreadyInLibrary = await db.LibraryItems.AnyAsync(item => item.UserId == userId && item.GameId == request.GameId, cancellationToken);

            if (alreadyInLibrary)
            {
                throw new DuplicateLibraryItemException(request.GameId);
            }

            var alreadyOnWishlist = await db.WishlistItems.AnyAsync(item => item.UserId == userId && item.GameId == request.GameId, cancellationToken);

            if (alreadyOnWishlist)
            {
                throw new DuplicateWishlistItemException(request.GameId);
            }

            var game = await gameService.GetGameAsync(request.GameId, cancellationToken);

            if ( game is null)
            {
                return null;
            }

            var dateNow = DateTime.UtcNow;

            WishlistItem item = new WishlistItem
            {
                UserId = userId,
                GameId = request.GameId,
                AddedAt = dateNow,
                UpdatedAt = dateNow
            };

            db.WishlistItems.Add(item);

            try
            {
                await db.SaveChangesAsync(cancellationToken);

            }catch(DbUpdateException ex) when (ex.IsDuplicateKey())
            {
                throw new DuplicateWishlistItemException(request.GameId, ex);
            }

            logger.LogInformation("User {UserId} added a game with id: {GameId} to their wishlist", userId, request.GameId);

            return ToDto(item, game);

        }
      
        public async Task<bool> RemoveAsync(string userId, int id, CancellationToken cancellationToken)
        {

            var item = await db.WishlistItems.FirstOrDefaultAsync(item => item.Id == id && item.UserId == userId, cancellationToken);

            if(item is null)
            {
                return false;
            }

            db.WishlistItems.Remove(item);
            await db.SaveChangesAsync(cancellationToken);

            return true;


        }
    }
}
