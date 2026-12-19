namespace GameVault.Api.Data
{
    /// <summary>
    /// A game on a user's library
    /// </summary>
    public class WishlistItem
    {
        public int Id { get; set; }
        public required string UserId { get; set; }

        public ApplicationUser User { get; set; } = null!;
        public int GameId { get; set; }
        public Game Game { get; set; } = null!;
        public DateTime AddedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

    }
}
