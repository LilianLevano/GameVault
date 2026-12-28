using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameVault.App.Services;
using GameVault.App.Views;

namespace GameVault.App.ViewModels
{
    /// <summary>
    /// Chooses the first page of the app: the tabs with a valid token, the login page without one.
    /// </summary>
    public partial class StartViewModel(ITokenStorage tokenStorage) : ObservableObject
    {
        [RelayCommand]
        private async Task StartAsync()
        {
            var token = await tokenStorage.GetValidTokenAsync();

            if (token is not null)
            {
                await Shell.Current.GoToAsync($"//{nameof(CatalogPage)}");
                return;
            }

            await Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
        }
    }
}
