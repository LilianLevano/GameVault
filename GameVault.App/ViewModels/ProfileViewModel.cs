using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameVault.App.Services;
using GameVault.App.Views;

namespace GameVault.App.ViewModels
{
    /// <summary>
    /// Profile tab
    /// </summary>
    public partial class ProfileViewModel(IProfileApiService profileApiService, ITokenStorage tokenStorage) : BaseViewModel
    {
        [ObservableProperty]
        private string greeting = string.Empty;

        [RelayCommand]
        private async Task LoadProfileAsync()
        {
            Greeting = string.Empty;

            await RunAsync(async () =>
            {
                var profile = await profileApiService.GetProfileAsync();

                if (profile is null)
                {
                    await Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
                    return;
                }

                Greeting = $"Welkom, {profile.FirstName}";
            });
        }

        [RelayCommand]
        private async Task LogoutAsync()
        {
            tokenStorage.Clear();
            await Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
        }
    }
}
