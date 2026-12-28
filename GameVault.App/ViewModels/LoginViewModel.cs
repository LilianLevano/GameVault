using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameVault.App.Controls;
using GameVault.App.Services;
using GameVault.App.Views;
using GameVault.Models;

namespace GameVault.App.ViewModels
{
    public partial class LoginViewModel(IAuthApiService authApiService) : BaseViewModel
    {
        [ObservableProperty]
        private string email = string.Empty;
        [ObservableProperty]
        private string password = string.Empty;

        [RelayCommand]
        private async Task LoginAsync()
        {
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                ShowMessage(MessageKind.Error, "Vul je e-mailadres en wachtwoord in.");
                return;
            }

            await RunAsync(async () =>
            {
                var login = await authApiService.LoginAsync(new LoginRequest(Email.Trim(), Password));

                if (login == false)
                {
                    ShowMessage(MessageKind.Error, "E-mail of wachtwoord is onjuist.");
                    return;
                }

                Password = string.Empty;
                await Shell.Current.GoToAsync($"//{nameof(CatalogPage)}");
            });
        }

        [RelayCommand]
        private async Task GoToRegisterAsync()
        {
            Message = string.Empty;
            await Shell.Current.GoToAsync(nameof(RegisterPage));
        }

    }
}
