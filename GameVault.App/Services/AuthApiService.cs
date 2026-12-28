using GameVault.Models;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Net.Http.Json;

namespace GameVault.App.Services
{
    public class AuthApiService(HttpClient httpClient, ITokenStorage tokenStorage) : IAuthApiService
    {
        public async Task<bool> LoginAsync(LoginRequest request)
        {
            var response = await httpClient.PostAsJsonAsync("api/auth/login", request);

            if (response.StatusCode == HttpStatusCode.BadRequest || response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return false;
            }
            else
            {
                response.EnsureSuccessStatusCode();
            }

            var login = await response.Content.ReadFromJsonAsync<AuthResponse>() 
                ?? throw new InvalidOperationException();

            await tokenStorage.SaveAsync(login);
            return true;
        }

        public async Task<IReadOnlyList<string>> RegisterAsync(RegisterRequest request)
        {
            var response = await httpClient.PostAsJsonAsync("api/auth/register", request);

            if(response.StatusCode == HttpStatusCode.BadRequest)
            {
                var problem = await response.Content.ReadFromJsonAsync<ApiValidationProblem>();
                var codes = problem?.Errors?.Keys.ToList();

                if(codes is null || codes.Count == 0)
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
