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

        public async Task<List<LibraryItemDto>?> GetAllAsync()
        {
            var response = await httpClient.GetAsync("api/library");
            return await ApiCallExtensions.ReadOrNullAsync<List<LibraryItemDto>>(response);
        }

        public async Task<LibraryItemDto?> GetAsync(int id)
        {
            var response = await httpClient.GetAsync($"api/library/{id}");

            return await ApiCallExtensions.ReadOrNullAsync<LibraryItemDto>(response);
        }

        public async Task<List<ProgressEntryDto>?> GetEntriesAsync(int id)
        {
            var response = await httpClient.GetAsync($"api/library/{id}/entries");

            return await ApiCallExtensions.ReadOrNullAsync<List<ProgressEntryDto>>(response);
        }

        public async Task<LibraryItemDto?> UpdateStatusAsync(int id, LibraryStatus status)
        {
            var request = new UpdateLibraryItemRequest(status);
            var response = await httpClient.PutAsJsonAsync($"api/library/{id}", request);

            return await ApiCallExtensions.ReadOrNullAsync<LibraryItemDto>(response);
        }

        public async Task<ProgressEntryDto?> AddEntryAsync(int id, string text)
        {
            var request = new ProgressEntryRequest(text);
            var response = await httpClient.PostAsJsonAsync($"api/library/{id}/entries", request);

            return await ApiCallExtensions.ReadOrNullAsync<ProgressEntryDto>(response);
        }

        public async Task<ProgressEntryDto?> UpdateEntryAsync(int id, int entryId, string text)
        {
            var request = new ProgressEntryRequest(text);

            var response = await httpClient.PutAsJsonAsync($"api/library/{id}/entries/{entryId}", request);

            return await ApiCallExtensions.ReadOrNullAsync<ProgressEntryDto>(response);
        }

        public async Task<bool> RemoveAsync(int id)
        {
            return await ApiCallExtensions.DeleteOrFalseAsync(httpClient, $"api/library/{id}");
        }

        public async Task<bool> RemoveEntryAsync(int id, int entryId)
        {
            return await ApiCallExtensions.DeleteOrFalseAsync(httpClient, $"api/library/{id}/entries/{entryId}");
        }
    }
}
