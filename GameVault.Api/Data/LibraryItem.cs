using GameVault.Models;

namespace GameVault.Api.Data
{
    /// <summary>
    /// A game in a user's library, with its status and its progress log.
    /// </summary>
    public class LibraryItem
    {
        public int Id { get; set; }
        public required string UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;
        public int GameId { get; set; }
        public Game Game { get; set; } = null!;
        public LibraryStatus Status { get; set; }

        public DateTime AddedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public List<ProgressEntry> ProgressEntries { get; set; } = [];
    }
}
