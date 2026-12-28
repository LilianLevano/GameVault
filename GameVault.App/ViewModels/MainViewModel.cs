using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameVault.App.Services; 

namespace GameVault.App.ViewModels
{
    /// <summary>
    /// Temp home page: shows that the token is sent to a protected endpoint
    /// </summary>
    public partial class MainViewModel(IProfileApiService profileApiService, ITokenStorage tokenStorage) : BaseViewModel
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

                if(profile is null)
                {
                    await Shell.Current.GoToAsync("//LoginPage");
                    return;
                }

                Greeting = $"Welkom, {profile.FirstName}";
            });
        }

        [RelayCommand]
        private async Task LogoutAsync()
        {
            tokenStorage.Clear();
            await Shell.Current.GoToAsync("//LoginPage");
        }
    }
    
}
