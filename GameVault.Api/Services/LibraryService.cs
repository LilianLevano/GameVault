using GameVault.Api.Data;
using GameVault.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace GameVault.Api.Services
{
    /// <summary>
    /// The library of a user and the progress log of each game in it.
    /// Every method receives the user id from the token, so a user only reaches their own data
    /// </summary>
    public class LibraryService(GameVaultDbContext db, GameService gameService, ILogger<LibraryService> logger)
    {

        private static LibraryItemDto toDto(LibraryItem item, GameDto game) => new (
            item.Id,
            game,
            item.Status,
            item.AddedAt,
            item.UpdatedAt
            );

        public async Task<List<LibraryItemDto>> GetLibraryAsync(string userId, CancellationToken cancellationToken)
        {
            var items = await db.LibraryItems.AsNoTracking().Include(item => item.Game).Where(item => item.UserId == userId).OrderByDescending(item => item.UpdatedAt).ToListAsync(cancellationToken);

            return items.Select(item => toDto(item, GameService.ToDto(item.Game) with { Description = null })).ToList();
        }

        public async Task<LibraryItemDto?> GetItemAsync(string userId, int id, CancellationToken cancellationToken)
        {
            var item = await db.LibraryItems.AsNoTracking().Include(item => item.Game).FirstOrDefaultAsync(item => item.Id == id && item.UserId == userId, cancellationToken);

            if(item is null)
            {
                return null;
            }

            return toDto(item, GameService.ToDto(item.Game));
        }

        public async Task<LibraryItemDto?> AddAsync (string userId, AddLibraryItemRequest request, CancellationToken cancellationToken)
        {
            var alreadyInLibrary = await db.LibraryItems.AnyAsync(item => item.UserId == userId && item.GameId == request.GameId, cancellationToken);

            if (alreadyInLibrary)
            {
                throw new DuplicateLibraryItemException(request.GameId);
            }

            var game = await gameService.GetGameAsync(request.GameId, cancellationToken);

            if(game is null)
            {
                return null;
            }

            var dateNow = DateTime.UtcNow;

            LibraryItem item = new LibraryItem
            {
                UserId = userId,
                GameId = request.GameId,
                Status = request.Status,
                AddedAt = dateNow,
                UpdatedAt = dateNow,
            };

            db.LibraryItems.Add(item);

            try
            {
               await db.SaveChangesAsync(cancellationToken);
            }
            catch(DbUpdateException ex) when (IsDuplicateKey(ex))
            {
                throw new DuplicateLibraryItemException(request.GameId, ex);
            }

            logger.LogInformation("User {UserId} added a Game {GameId} to their library.", userId, request.GameId);

            return toDto(item, game);
        }

        public async Task<LibraryItemDto?> UpdateStatusAsync(string userId, int id, UpdateLibraryItemRequest request, CancellationToken cancellationToken)
        {
            var item = await db.LibraryItems
                .Include(item => item.Game)
                .FirstOrDefaultAsync(item => item.Id == id && item.UserId == userId, cancellationToken);

            if(item is null)
            {
                return null;
            }

            item.Status = request.Status;
            item.UpdatedAt = DateTime.UtcNow;

            await db.SaveChangesAsync(cancellationToken);

            return toDto(item, GameService.ToDto(item.Game));

        }

        public async Task<bool> RemoveAsync (string userId, int id, CancellationToken cancellationToken)
        {
            var item = await db.LibraryItems
                .FirstOrDefaultAsync(item => item.Id == id && item.UserId == userId, cancellationToken);

            if (item is null)
            {
                return false;
            }

            // the DB deletes the progress log (cascade delete)
            db.LibraryItems.Remove(item);
            await db.SaveChangesAsync(cancellationToken);

            return true;
        }

        // ------- PROGRESS LOG -------- 

        public async Task<List<ProgressEntryDto>?> GetEntriesAsync(string userId, int libraryItemId, CancellationToken cancellationToken)
        {
            if (!await ItemExistsAsync(userId, libraryItemId, cancellationToken))
            {
                return null;
            }

            var entries = await db.ProgressEntries
               .AsNoTracking()
               .Where(entry => entry.LibraryItemId == libraryItemId)
               .OrderByDescending(entry => entry.CreatedAt)
               .ToListAsync(cancellationToken);

            return entries.Select(entry => toDto(entry)).ToList();

        }

        public async Task<ProgressEntryDto?> AddEntryAsync(string userId, int libraryItemId, ProgressEntryRequest request, CancellationToken cancellationToken)
        {
            if (!await ItemExistsAsync(userId, libraryItemId, cancellationToken))
            {
                return null;
            }

            var dateNow = DateTime.UtcNow;

            var entry = new ProgressEntry
            {
                LibraryItemId = libraryItemId,
                Text = request.Text,
                CreatedAt = dateNow,
                UpdatedAt = dateNow
            };

            db.ProgressEntries.Add(entry);
            await db.SaveChangesAsync(cancellationToken);

            return toDto(entry);
        }

        public async Task<ProgressEntryDto?> UpdateEntryAsync(string userId, int libraryItemId, int entryId, ProgressEntryRequest request, CancellationToken cancellationToken)
        {
            var entry = await FindEntryAsync(userId, libraryItemId, entryId, cancellationToken);

            if (entry is null)
            {
                return null;
            }

            entry.Text = request.Text;
            entry.UpdatedAt = DateTime.UtcNow;

            await db.SaveChangesAsync(cancellationToken);

            return toDto(entry);
        }

        public async Task<bool> RemoveEntryAsync(string userId, int libraryItemId, int entryId, CancellationToken cancellationToken)
        {
            var entry = await FindEntryAsync(userId, libraryItemId, entryId, cancellationToken);

            if (entry is null)
            {
                return false;
            }

            db.ProgressEntries.Remove(entry);
            await db.SaveChangesAsync(cancellationToken);

            return true;
        }

        // ---------- Helpers ----------

        private Task<bool> ItemExistsAsync(string userId, int libraryItemId, CancellationToken cancellationToken) =>
            db.LibraryItems.AnyAsync(item => item.Id == libraryItemId && item.UserId == userId, cancellationToken);

        // ProgressEntry has no UserId: the owner is checked through its library item
        private Task<ProgressEntry?> FindEntryAsync(string userId, int libraryItemId, int entryId, CancellationToken cancellationToken) =>
            db.ProgressEntries.FirstOrDefaultAsync(
                entry => entry.Id == entryId && entry.LibraryItemId == libraryItemId && entry.LibraryItem.UserId == userId, cancellationToken);

        private static ProgressEntryDto toDto(ProgressEntry entry) => new(
            entry.Id,
            entry.LibraryItemId,
            entry.Text,
            entry.CreatedAt,
            entry.UpdatedAt);

        // 2601 and 2627 are the SQL Server errors for a duplicate value in a unique index or key
        // Other error, such as foreign key, must not become a 409
        private static bool IsDuplicateKey(DbUpdateException exception) => exception.InnerException is SqlException { Number: 2601 or 2627 };
       
    }
}
