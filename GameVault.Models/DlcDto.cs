namespace GameVault.Models
{
    /// <summary>
    /// Additional content (DLC, expansion) of a game, coming from RAWG.
    /// Id is the RAWG id of the DLC.
    /// </summary>
    public record DlcDto(
        int Id,
        string Name,
        string? ImageUrl,
        DateOnly? Released);
    
}
