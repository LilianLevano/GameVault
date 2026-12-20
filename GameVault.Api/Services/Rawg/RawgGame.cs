namespace GameVault.Api.Services.Rawg
{
    /// <summary>
    /// A game as returned by RAWG, used by the search results and the detail endpoint
    /// DescriptionRaw is only sent by the detail endpoint: it stays null in search result
    /// </summary>
    public class RawgGame
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Plain text version of the description (RAWG also sends an HTML version)
        public string? DescriptionRaw { get; set; }

        public DateOnly? Released { get; set; }

        public string? BackgroundImage { get; set; }

        public double Rating { get; set; }

        public List<RawgGenre> Genres { get; set; } = [];

    }
}

