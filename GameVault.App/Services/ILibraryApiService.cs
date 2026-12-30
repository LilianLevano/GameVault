using GameVault.App.Models;
using GameVault.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameVault.App.Services
{
    public interface ILibraryApiService
    {
        Task<List<LibraryItemDto>?> GetAllAsync();
        Task<AddGameResult> AddAsync(int gameId, LibraryStatus status);


        // Every method below gives null or false if the user is not logged in anymore (401).
        // id is always the id of the library item, not the id of the game.

        Task<LibraryItemDto?> GetAsync(int id);
        Task<LibraryItemDto?> UpdateStatusAsync(int id, LibraryStatus status);
        Task<bool> RemoveAsync(int id);

        Task<List<ProgressEntryDto>?> GetEntriesAsync(int id);
        Task<ProgressEntryDto?> AddEntryAsync(int id, string text);
        Task<ProgressEntryDto?> UpdateEntryAsync(int id, int entryId, string text);
        Task<bool> RemoveEntryAsync(int id, int entryId);
    }
}
