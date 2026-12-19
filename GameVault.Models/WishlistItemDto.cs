namespace GameVault.Models
{
    /// <summary>
    /// A game on the user's wishlist
    /// </summary>
    public record WishlistItemDto(
        int Id,
        GameDto Game,
        DateTime AddedAt,
        DateTime UpdatedAt);
}
