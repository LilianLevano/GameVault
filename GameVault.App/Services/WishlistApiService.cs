using GameVault.App.Models;
using GameVault.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameVault.App.Services
{
    public class WishlistApiService(HttpClient httpClient) : IWishlistApiService
    {
        private const string AlreadyInLibraryTitle = "Game already in library";
        public async Task<AddGameResult> AddAsync(int gameId)
        {
            var request = new AddWishlistItemRequest(gameId);

            var response = await httpClient.PostAsJsonAsync("api/wishlist", request);

            if(response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return AddGameResult.SessionExpired;
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                var problem = await response.Content.ReadFromJsonAsync<ApiProblem>();
                if(problem?.Title == AlreadyInLibraryTitle)
                {
                    return AddGameResult.AlreadyInLibrary;
                }

                return AddGameResult.AlreadyOnWishlist;
            }

            response.EnsureSuccessStatusCode();

            return AddGameResult.Added;
        }

        public async Task<List<WishlistItemDto>?> GetAllAsync()
        {
            var response = await httpClient.GetAsync($"api/wishlist");
            return await ApiCallExtensions.ReadOrNullAsync<List<WishlistItemDto>>(response);
        }

        public async Task<bool> RemoveAsync(int id)
        {
            return await ApiCallExtensions.DeleteOrFalseAsync(httpClient, $"api/wishlist/{id}");
        }
    }
}
