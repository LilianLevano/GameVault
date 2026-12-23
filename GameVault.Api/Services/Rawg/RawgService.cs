using System.Net;
using System.Text.Json;
using GameVault.Api.Options;
using GameVault.Models;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

namespace GameVault.Api.Services.Rawg
{
    /// <summary>
    /// Types HttpClient for the Rawg API: build the URLs with the API key,
    /// reads the JSON and turns every RAWG failure into a RawgUnavailableException.
    /// </summary>
    public class RawgService(HttpClient httpClient, IOptions<RawgOptions> rawgOptions, ILogger<RawgService> logger) : IRawgService
    {


        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        };

        private readonly RawgOptions _rawg = rawgOptions.Value;

        public async Task<RawgListResponse<RawgGame>> SearchGamesAsync(GameSearchRequest request, CancellationToken cancellationToken)
        {
            var url = BuildUrl("games", new Dictionary<string, string?>
            {
                ["search"] = request.Search,
                ["genres"] = request.Genre,
                ["page"] = request.Page.ToString(),
                ["page_size"] = request.PageSize.ToString()
            });

            using var response = await GetAsync(url, cancellationToken);

            if(response.StatusCode == HttpStatusCode.NotFound)
            {
                return new RawgListResponse<RawgGame>();
            }

            return await response.Content.ReadFromJsonAsync<RawgListResponse<RawgGame>>(JsonOptions, cancellationToken) ?? new RawgListResponse<RawgGame>();
        }

        public async Task<RawgGame?> GetGameAsync(int id, CancellationToken cancellationToken)
        {
            using var response = await GetAsync(BuildUrl($"games/{id}"), cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                logger.LogInformation("Game {GameId} not found on RAWG", id);
                return null;
            }

            return await response.Content.ReadFromJsonAsync<RawgGame>(JsonOptions, cancellationToken);
        }


        /// <summary>
        /// Adds the API key and the other parameters to the path, e.g. "games?search=zelda&amp;key=...".
        /// </summary>
        private string BuildUrl(string path, Dictionary<string, string?>? query = null)
        {
            query ??= new Dictionary<string, string?>();

            // RAWG only accepts the key in the query string, so the full URL must never be logged
            query["key"] = _rawg.ApiKey;

            // Encodes the values (spaces, accents, &...) so they cannot break the URL
            return QueryHelpers.AddQueryString(path, query);
        }

        /// <summary>
        /// Sends the GET request. Returns the response for a success or a 404,
        /// throws RawgUnavailableException for everything else.
        /// </summary>
        private async Task<HttpResponseMessage> GetAsync(string url, CancellationToken cancellationToken)
        {
            HttpResponseMessage response;

            try
            {
                response = await httpClient.GetAsync(url, cancellationToken);
            }
            catch (HttpRequestException ex)
            {
                // Network error: no internet, unknown host, connection refused...
                logger.LogError(ex, "RAWG could not be reached");
                throw new RawgUnavailableException(ex);
            }
            catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
            {
                // The HttpClient timeout expired (the caller did not cancel the request)
                logger.LogError(ex, "RAWG did not answer in time");
                throw new RawgUnavailableException(ex);
            }

            if (response.IsSuccessStatusCode || response.StatusCode == HttpStatusCode.NotFound)
            {
                return response;
            }

            // 401 (wrong API key), 429 (quota exceeded), 5xx (RAWG is down)...
            // Only the status code is logged: the URL contains the API key
            logger.LogError("RAWG answered with status code {StatusCode}", (int)response.StatusCode);
            response.Dispose();
            throw new RawgUnavailableException();
        }

        /// <summary>
        /// DLC and special editions of a game. Only the first 40 are read (RAWG max. per page
        /// </summary>
        public async Task<List<RawgGame>> GetAdditionsAsync(int gameId, CancellationToken cancellationToken)
        {
            var url = BuildUrl($"games/{gameId}/additions", new Dictionary<string, string?>
            {
                ["page_size"] = "40"
            });

            using var response = await GetAsync(url, cancellationToken);

            if(response.StatusCode == HttpStatusCode.NotFound)
            {
                return [];
            }

            var additions = await response.Content.ReadFromJsonAsync<RawgListResponse<RawgGame>>(JsonOptions, cancellationToken) ?? new RawgListResponse<RawgGame>();

            if(additions.Count > additions.Results.Count)
            {
                logger.LogWarning("Game {GameId} has {TotalCount} additions on RAWG, only the first {KeptCount} are kept", gameId, additions.Count, additions.Results.Count);
            }

            return additions.Results;
        }
    }
}
