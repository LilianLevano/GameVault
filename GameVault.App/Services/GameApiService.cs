using GameVault.Models;
using System.Net.Http.Json;

namespace GameVault.App.Services
{
    public class GameApiService(HttpClient httpClient) : IGameApiService
    {
        public async Task<PagedResult<GameDto>?> SearchGamesAsync(string? search, string? genre, int page, int pageSize)
        {

            string url = $"api/games?page={page}&pageSize={pageSize}" +
                $"{(string.IsNullOrWhiteSpace(search) ? "" : $"&search={Uri.EscapeDataString(search)}")}" +
                $"{(string.IsNullOrWhiteSpace(genre) ? "" : $"&genre={Uri.EscapeDataString(genre)}")}";

            var response = await httpClient.GetAsync(url);

            if(response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return null;
            }
            else
            {
                response.EnsureSuccessStatusCode();
            }

            var games = await response.Content.ReadFromJsonAsync<PagedResult<GameDto>>();
            return games;

        }

        public async Task<List<DlcDto>?> GetDlcsAsync(int id)
        {
            string url = $"api/games/{id}/dlcs";

            var response = await httpClient.GetAsync(url);

            if(response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return null;
            }
            else
            {
                response.EnsureSuccessStatusCode();
            }

            var dlcs = await response.Content.ReadFromJsonAsync<List<DlcDto>>();
            return dlcs;
        }

        public async Task<GameDto?> GetGameAsync(int id)
        {
            string url = $"api/games/{id}";

            var response = await httpClient.GetAsync(url);

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return null;
            }
            else
            {
                response.EnsureSuccessStatusCode();
            }

            var game = await response.Content.ReadFromJsonAsync<GameDto>();
            return game;
          
        }
    }
}
