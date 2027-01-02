using GameVault.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameVault.App.Services
{
    public interface IProfileApiService
    {
        /// <summary>
        /// Returns null if the user is not logged in anymore (401).
        /// </summary>
        Task<ProfileResponse?> GetProfileAsync();

        Task<IReadOnlyList<string>?> UpdateProfileAsync(UpdateProfileRequest request);
        Task<IReadOnlyList<string>?> ChangePasswordAsync(ChangePasswordRequest request);
    }
}
