using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameVault.App.Models;
using GameVault.App.Services;
using GameVault.App.Views;
using GameVault.Models;
using System.Collections.ObjectModel;

namespace GameVault.App.ViewModels
{
    /// <summary>
    /// Profile tab: who is logged in, and how many games the library has per status.
    /// </summary>
    public partial class ProfileViewModel(
        IProfileApiService profileApiService,
        ILibraryApiService libraryApiService,
        ITokenStorage tokenStorage) : BaseViewModel
    {
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasProfile), nameof(FullName), nameof(Initials))]
        private ProfileResponse? profile;

        // True only after a successful call: "no games" and "not loaded" are not the same
        [ObservableProperty]
        private bool hasStats;

        [ObservableProperty]
        private string totalText = string.Empty;

        public ObservableCollection<LibraryStatusCount> Stats { get; } = [];

        public bool HasProfile => Profile is not null;
        public string FullName => Profile is not null ? $"{Profile.FirstName} {Profile.LastName}" : string.Empty;
        public string Initials => Profile is not null ? $"{string.Concat(Profile.FirstName.Take(1)).ToUpper()}{string.Concat(Profile.LastName.Take(1)).ToUpper()}" : string.Empty; 

        [RelayCommand]
        private Task LoadProfileAsync() => RunAsync(async () =>
        {

            Profile = null;
            HasStats = false;
            Stats.Clear();

            var response = await profileApiService.GetProfileAsync();
            if(response is null)
            {
                await GoToLoginAsync();
                return;
            }

            Profile = response;

            var library = await libraryApiService.GetAllAsync();
            if(library is null)
            {
                await GoToLoginAsync();
                return;
            }

            ShowStats(library);

        });

        /// <summary>
        /// Counts the games of the library per status. No call to the API.
        /// </summary>
        private void ShowStats(List<LibraryItemDto> items)
        {
            foreach(var status in LibraryStatusOption.All)
            {
                var count = items.Count(item => item.Status == status.Status);
                Stats.Add(new LibraryStatusCount(status.Status, count));
            }

            TotalText = items.Count switch
            {
                0 => "Nog geen games",
                1 => "1 game",
                _ => $"{items.Count} games"
            };

            HasStats = true;
        }

        [RelayCommand]
        private Task EditProfileAsync() => Shell.Current.GoToAsync(nameof(EditProfilePage));


        [RelayCommand]
        private async Task LogoutAsync()
        {
            tokenStorage.Clear();
            await GoToLoginAsync();
        }

        private static Task GoToLoginAsync() => Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
    }
}