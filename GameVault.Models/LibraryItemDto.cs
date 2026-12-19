namespace GameVault.Models
{
    /// <summary>
    /// A game in the user's library, with its current status
    /// </summary>
    public record LibraryItemDto(
        int Id,
        GameDto Game,
        LibraryStatus Status,
        DateTime AddedAt,
        DateTime UpdatedAt);
    
}
