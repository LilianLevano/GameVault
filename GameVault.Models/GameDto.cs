namespace GameVault.Models
{
    /// <summary>
    /// Game data coming from RAWG, as returned by the API.
    /// Id is the RAWG id. Description is only filled on the detail endpoint.
    /// </summary>
    public record GameDto(
        int Id,
        string Name,
        string? Description,
        string? ImageUrl,
        DateOnly? Released,
        double? Rating,
        IReadOnlyList<string> Genres);
}
