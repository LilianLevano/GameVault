namespace GameVault.Api.Services.Rawg
{
    /// <summary>
    /// A page of results as returned by the RAWG list endpoint
    /// </summary>
    public class RawgListResponse<T>
    {
        // Total number of results for the whole seach, not only current page
        public int Count { get; set; }

        public List<T> Results { get; set; } = [];
    }
}
