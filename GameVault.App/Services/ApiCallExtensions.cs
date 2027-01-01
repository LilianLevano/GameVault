using System.Net;
using System.Net.Http.Json;

namespace GameVault.App.Services
{
    /// <summary>
    /// Handling of API responses, shared by the services.
    /// </summary>
    public static class ApiCallExtensions
    {
        /// <summary>
        /// Reads the body of a response. Returns null if the user is not logged in anymore (401).
        /// </summary>
        public static async Task<T?> ReadOrNullAsync<T>(this HttpResponseMessage response) where T : class
        {
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<T>();
        }

        /// <summary>
        /// Sends a DELETE. Returns false if the user is not logged in anymore (401).
        /// </summary>
        public static async Task<bool> DeleteOrFalseAsync(this HttpClient httpClient, string url)
        {
            var response = await httpClient.DeleteAsync(url);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return false;
            }

            response.EnsureSuccessStatusCode();
            return true;
        }
    }
}