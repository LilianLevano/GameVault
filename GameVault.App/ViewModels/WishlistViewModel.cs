using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameVault.App.Controls;
using GameVault.App.Models;
using GameVault.App.Services;
using GameVault.App.Views;
using GameVault.Models;

namespace GameVault.App.ViewModels
{
    /// <summary>
    /// Wishlist tab: the games the user wants to buy. A bought game moves to the library.
    /// </summary>
    public partial class WishlistViewModel(
        IWishlistApiService wishlistApiService,
        ILibraryApiService libraryApiService) : BaseViewModel
    {
        private const string Cancel = "Annuleren";
        private const string Delete = "Verwijderen";

        // Both texts stay empty as long as the list is not loaded
        [ObservableProperty]
        private string countText = string.Empty;

        [ObservableProperty]
        private string emptyText = string.Empty;

        public ObservableCollection<WishlistItemDto> Items { get; } = [];

        [RelayCommand]
        private Task LoadAsync() => RunAsync(async () =>
        {
            Items.Clear();
            CountText = string.Empty;
            EmptyText = string.Empty;

            var items = await wishlistApiService.GetAllAsync();
            if(items is null)
            {
                await GoToLoginAsync();
                return;
            }

            foreach(var item in items)
            {
                Items.Add(item);
            }

            RefreshTexts();
        });

        /// <summary>
        /// Updates the texts that depend on the number of games. Only call it when the list is loaded.
        /// </summary>
        private void RefreshTexts() 
        {

            CountText = Items.Count switch
            {
                0 => string.Empty,
                1 => "1 game",
                _ => $"{Items.Count} games"
            };

            EmptyText = Items.Count == 0 ? "Je wishlist is nog leeg. Voeg een game toe vanuit de catalogus." : string.Empty;
        }

        [RelayCommand]
        private async Task OpenGameAsync(WishlistItemDto item)
        {
            await Shell.Current.GoToAsync(nameof(GameDetailPage), new ShellNavigationQueryParameters { [GameDetailViewModel.GameIdKey] = item.Game.Id });
        }

        [RelayCommand]
        private async Task RemoveItemAsync(WishlistItemDto item)
        {

            var confirmed = await Shell.Current.DisplayAlertAsync("Game verwijderen?", $"{item.Game.Name} wordt verwijderd van je wishlist.", Delete, Cancel);

            if (!confirmed)
            {
                return;
            }

            await RunAsync(async () =>
            {
                var deleted = await wishlistApiService.RemoveAsync(item.Id);

                if (!deleted)
                {
                    await GoToLoginAsync();
                    return;
                }

                Items.Remove(item);
                RefreshTexts();
                ShowMessage(MessageKind.Success, $"{item.Game.Name} is verwijderd van je wishlist.");
            });
        }

        [RelayCommand]
        private Task MarkAsBoughtAsync(WishlistItemDto item) => RunAsync(async () =>
        {
            var toLibrary = await libraryApiService.AddAsync(item.Game.Id, LibraryStatus.Backlog);

            if(toLibrary == AddGameResult.SessionExpired)
            {
                await GoToLoginAsync();
                return;
            }

            Items.Remove(item);
            RefreshTexts();

            if(toLibrary == AddGameResult.Added)
            {
                ShowMessage(MessageKind.Success, $"{item.Game.Name} staat nu in je bibliotheek.");
            }
            else if (toLibrary == AddGameResult.AlreadyInLibrary)
            {
                ShowMessage(MessageKind.Info, $"{item.Game.Name} stond al in je bibliotheek.");
            }
        });   
        
        private static Task GoToLoginAsync() => Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
    }
}