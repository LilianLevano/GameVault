namespace GameVault.Models
{
    /// <summary>
    /// One entry of the progress log of a library item
    /// </summary>
    public record ProgressEntryDto(
        int Id,
        int LibraryItemId,
        string Text,
        DateTime CreatedAt,
        DateTime UpdatedAt);
}
