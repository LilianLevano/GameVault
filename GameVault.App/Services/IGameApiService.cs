using GameVault.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameVault.App.Services
{

    public interface IGameApiService
    {
        Task<PagedResult<GameDto>?> SearchGamesAsync(string? search, string? genre, int page, int pageSize);

        Task<GameDto?> GetGameAsync(int id);

        Task<List<DlcDto>?> GetDlcsAsync(int id);

    }
}
