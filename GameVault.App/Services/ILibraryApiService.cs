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
    }
}
