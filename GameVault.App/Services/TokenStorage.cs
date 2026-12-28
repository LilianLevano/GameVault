using GameVault.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace GameVault.App.Services
{
    /// <summary>
    /// Keeps the token is SecureStorage, the encrypted storage of the device
    /// </summary>
    public class TokenStorage : ITokenStorage
    {

        private const string TokenKey = "auth_token";
        private const string ExpiresAtKey = "auth_expires-at";


        public async Task SaveAsync(AuthResponse auth)
        {
            await SecureStorage.Default.SetAsync(TokenKey, auth.Token);

            var expiresAtString = auth.ExpiresAt.ToString("O", CultureInfo.InvariantCulture);

            await SecureStorage.Default.SetAsync(ExpiresAtKey, expiresAtString);
        
        }

        public async Task<string?> GetValidTokenAsync()
        {
            try
            {
                var token = await SecureStorage.Default.GetAsync(TokenKey);

                if (token is null)
                {
                    return null;
                }

                var date = await SecureStorage.Default.GetAsync(ExpiresAtKey);

                if (date is null || !DateTime.TryParse(date, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var expiresAt))
                {
                    return null;
                }

                if (expiresAt <= DateTime.UtcNow)
                {
                    Clear();
                    return null;
                }

                return token;
            }catch(Exception)
            {
                Clear();
                return null;
            }
        }

        public void Clear()
        {
            SecureStorage.Default.Remove(TokenKey);
            SecureStorage.Default.Remove(ExpiresAtKey);
        }




    }
}
