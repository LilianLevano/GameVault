using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameVault.App.Controls;
using GameVault.App.Services;
using GameVault.App.Views;
using GameVault.Models;

namespace GameVault.App.ViewModels
{
    /// <summary>
    /// Form to change the name, the email and the password of the user.
    /// </summary>
    public partial class EditProfileViewModel(IProfileApiService profileApiService) : BaseViewModel
    {
        // The profile as the API knows it, to find out if the user changed something. null = not loaded
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasProfile))]
        private ProfileResponse? savedProfile;

        [ObservableProperty]
        private string firstName = string.Empty;

        [ObservableProperty]
        private string lastName = string.Empty;

        [ObservableProperty]
        private string email = string.Empty;

        [ObservableProperty]
        private string currentPassword = string.Empty;

        [ObservableProperty]
        private string newPassword = string.Empty;

        [ObservableProperty]
        private string confirmPassword = string.Empty;

        public bool HasProfile => SavedProfile is not null;

        // One filled field is enough: then the user wants to change the password
        private bool WantsNewPassword =>
            !string.IsNullOrWhiteSpace(CurrentPassword)
            || !string.IsNullOrWhiteSpace(NewPassword)
            || !string.IsNullOrWhiteSpace(ConfirmPassword);

        [RelayCommand]
        private async Task LoadAsync()
        {
            // Load only once: never overwrite what the user is typing
            if (SavedProfile is not null)
            {
                return;
            }

            await RunAsync(async () =>
            {
                var profile = await profileApiService.GetProfileAsync();

                if (profile is null)
                {
                    await GoToLoginAsync();
                    return;
                }

                SavedProfile = profile;
                FirstName = profile.FirstName;
                LastName = profile.LastName;
                Email = profile.Email;
            });
        }

        /// <summary>
        /// Checks the form without the API. Returns the message for the user, or null if everything is fine.
        /// </summary>
        private string? Validate()
        {
            if (string.IsNullOrWhiteSpace(FirstName)
                || string.IsNullOrWhiteSpace(LastName)
                || string.IsNullOrWhiteSpace(Email))
            {
                return "Vul je voornaam, achternaam en e-mail in.";
            }

            if (!WantsNewPassword)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(CurrentPassword)
                || string.IsNullOrWhiteSpace(NewPassword)
                || string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                return "Vul de drie wachtwoordvelden in.";
            }

            return NewPassword == ConfirmPassword ? null : "De wachtwoorden komen niet overeen.";
        }

        /// <summary>
        /// Saves the name and the email. Returns false if it did not work: the user then already sees why.
        /// </summary>
        private async Task<bool> SaveProfileAsync(ProfileResponse edited)
        {
            var errors = await profileApiService.UpdateProfileAsync(
                new UpdateProfileRequest(edited.FirstName, edited.LastName, edited.Email));

            if (errors is null)
            {
                await GoToLoginAsync();
                return false;
            }

            if (errors.Count > 0)
            {
                ShowMessage(MessageKind.Error, RegisterErrorMessages.ToMessage(errors));
                return false;
            }

            // A second try must not send the same profile again
            SavedProfile = edited;
            return true;
        }

        /// <summary>
        /// Saves the new password. Returns false if it did not work: the user then already sees why.
        /// </summary>
        private async Task<bool> SavePasswordAsync(bool profileSaved)
        {
            var errors = await profileApiService.ChangePasswordAsync(
                new ChangePasswordRequest(CurrentPassword, NewPassword));

            if (errors is null)
            {
                await GoToLoginAsync();
                return false;
            }

            if (errors.Count > 0)
            {
                var text = RegisterErrorMessages.ToMessage(errors);

                if (profileSaved)
                {
                    text = $"Je gegevens zijn opgeslagen, maar je wachtwoord niet.{Environment.NewLine}{text}";
                }

                ShowMessage(MessageKind.Error, text);
                return false;
            }

            CurrentPassword = string.Empty;
            NewPassword = string.Empty;
            ConfirmPassword = string.Empty;
            return true;
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            var problem = Validate();

            if (problem is not null)
            {
                ShowMessage(MessageKind.Error, problem);
                return;
            }

            // Records compare their values, so != tells if the user changed something
            var edited = new ProfileResponse(FirstName.Trim(), LastName.Trim(), Email.Trim());
            var profileChanged = edited != SavedProfile;
            var passwordChanged = WantsNewPassword;

            if (!profileChanged && !passwordChanged)
            {
                ShowMessage(MessageKind.Info, "Er zijn geen wijzigingen.");
                return;
            }

            await RunAsync(async () =>
            {
                // The profile first: if the password fails after it, trying again is safe
                if (profileChanged && !await SaveProfileAsync(edited))
                {
                    return;
                }

                if (passwordChanged && !await SavePasswordAsync(profileChanged))
                {
                    return;
                }

                ShowMessage(MessageKind.Success, "Je wijzigingen zijn opgeslagen.");
            });
        }

        [RelayCommand]
        private Task GoBackAsync() => Shell.Current.GoToAsync("..");

        private static Task GoToLoginAsync() => Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
    }
}