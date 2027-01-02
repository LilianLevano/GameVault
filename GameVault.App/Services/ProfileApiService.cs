using GameVault.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Http.Json;
using System.Net;

namespace GameVault.App.Services
{
    public class ProfileApiService(HttpClient httpClient) : IProfileApiService
    {
        public async Task<ProfileResponse?> GetProfileAsync()
        {
            var response = await httpClient.GetAsync("api/profile");

            if(response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return null;
            }
            else
            {
                response.EnsureSuccessStatusCode();
            }

            var profile = await response.Content.ReadFromJsonAsync<ProfileResponse>();
            return profile;
        }

        public async Task<IReadOnlyList<string>?> UpdateProfileAsync(UpdateProfileRequest request)
        {
            var response = await httpClient.PutAsJsonAsync("api/profile", request);

            return await ReadErrorCodesAsync(response);
        }

        public async Task<IReadOnlyList<string>?> ChangePasswordAsync(ChangePasswordRequest request)
        {
            var response = await httpClient.PutAsJsonAsync("api/profile/password", request);

            return await ReadErrorCodesAsync(response);
        }

        /// <summary>
        /// Gives the error codes of a response. An empty list means success, null means not logged in anymore (401).
        /// </summary>
        private static async Task<IReadOnlyList<string>?> ReadErrorCodesAsync(HttpResponseMessage response)
        {
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return null;
            }

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                var problem = await response.Content.ReadFromJsonAsync<ApiValidationProblem>();
                var codes = problem?.Errors?.Keys.ToList();

                if (codes is null || codes.Count == 0)
                {
                    return ["Unknown"];
                }

                return codes;
            }

            response.EnsureSuccessStatusCode();
            return [];
        }
    }
}
