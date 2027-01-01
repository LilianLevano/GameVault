using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameVault.App.Controls;
using GameVault.App.Services;
using GameVault.App.Views;
using GameVault.Models;

namespace GameVault.App.ViewModels
{
    public partial class RegisterViewModel(IAuthApiService authApiService) : BaseViewModel
    {
        [ObservableProperty]
        private string firstName = string.Empty;

        [ObservableProperty]
        private string lastName = string.Empty;

        [ObservableProperty]
        private string email = string.Empty;

        [ObservableProperty]
        private string password = string.Empty;

        [ObservableProperty]
        private string confirmPassword = string.Empty;

        [RelayCommand]
        private async Task RegisterAsync()
        {
            if (string.IsNullOrWhiteSpace(FirstName)
                || string.IsNullOrWhiteSpace(LastName)
                || string.IsNullOrWhiteSpace(Email)
                || string.IsNullOrWhiteSpace(Password)
                || string.IsNullOrWhiteSpace(ConfirmPassword)
                )
            {
                ShowMessage(MessageKind.Error, "Vul alle velden in.");
                return;
            }

            if(Password != ConfirmPassword)
            {
                ShowMessage(MessageKind.Error, "De wachtwoorden komen niet overeen.");
                return;
            }

            await RunAsync(async () =>
            {
                var request = new RegisterRequest(FirstName.Trim(), LastName.Trim(), Email.Trim(), Password);
                var register = await authApiService.RegisterAsync(request);

                if(register.Count > 0)
                {
                    ShowMessage(MessageKind.Error, RegisterErrorMessages.ToMessage(register));
                    return;
                }

                var loginRequest = new LoginRequest(Email.Trim(), Password);
                var login = await authApiService.LoginAsync(loginRequest);

                if(login == true)
                {
                    // A new Shell: the tabs must not keep open pages of the previous account
                    Application.Current!.Windows[0].Page = new AppShell();
                }
                else
                {
                    await Shell.Current.GoToAsync("..");
                }
            });
        }

        [RelayCommand]
        private async Task GoToLoginAsync()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
