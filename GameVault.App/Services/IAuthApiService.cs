using GameVault.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameVault.App.Services
{
    public interface IAuthApiService
    {
        /// <summary>
        /// Logs in and stores the token. Returns false if the email or the password is wrong.
        /// </summary>
        Task<bool> LoginAsync(LoginRequest request);

        /// <summary>
        /// Creates an account. Returnds the error codes of the API, or an empty list if it succeeded.
        /// </summary>
        Task<IReadOnlyList<string>> RegisterAsync(RegisterRequest request);
    }
}
