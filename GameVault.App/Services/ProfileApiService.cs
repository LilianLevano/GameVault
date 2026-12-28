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
    }
}
