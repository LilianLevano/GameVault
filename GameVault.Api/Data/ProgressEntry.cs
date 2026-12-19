using System.ComponentModel.DataAnnotations;

namespace GameVault.Api.Data
{
    /// <summary>
    /// One entry of the progress log of a libnrary item.
    /// </summary>
    public class ProgressEntry
    {
        public int Id { get; set; }
        public int LibraryItemId { get; set; }
        public LibraryItem LibraryItem { get; set; } = null!;

        [MaxLength(2000)]
        public required string Text { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
