using GameVault.App.Models;
using GameVault.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameVault.App.Services
{
    public interface IWishlistApiService
    {
        Task<AddGameResult> AddAsync(int gameId);
        Task<List<WishlistItemDto>?> GetAllAsync();
        Task<bool> RemoveAsync(int id);
    }
}
