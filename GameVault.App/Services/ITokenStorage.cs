using GameVault.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameVault.App.Services
{

    public interface ITokenStorage
    {
        Task SaveAsync(AuthResponse auth);

        /// <summary>
        /// Returns null if there is not token or if it has expired
        /// </summary>
        Task<string?> GetValidTokenAsync();
        void Clear();
    }
}
