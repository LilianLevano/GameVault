using GameVault.App.Models;
using GameVault.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameVault.App.Services
{
    public class LibraryApiService(HttpClient httpClient) : ILibraryApiService
    {
        public async Task<AddGameResult> AddAsync(int gameId, LibraryStatus status)
        {
            var request = new AddLibraryItemRequest(gameId, status);

            var response = await httpClient.PostAsJsonAsync("api/library", request);

            if(response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return AddGameResult.SessionExpired;
            }
            else if(response.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                return AddGameResult.AlreadyInLibrary;
            }
            else
            {
                response.EnsureSuccessStatusCode();
            }

            return AddGameResult.Added;
        }
    }
}
