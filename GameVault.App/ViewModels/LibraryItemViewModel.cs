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
    /// Page of one game in the library
    /// </summary>
    public partial class LibraryItemViewModel(ILibraryApiService libraryApiService) : BaseViewModel, IQueryAttributable
    {

        public const string ItemIdKey = "libraryItemId";

        // Same limit as ProgressEntryRequest
        private const int MaxEntryLength = 2000;

        private const string Cancel = "Annuleren";
        private const string Edit = "Bewerken";
        private const string Delete = "Verwijderen";

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasItem))]
        private LibraryItemDto? item;

        [ObservableProperty]
        private string newEntryText = string.Empty;

        // Empty as long as the log is not loaded
        [ObservableProperty]
        private string entryCountText = string.Empty;

        // Entries on screen
        public ObservableCollection<ProgressEntryDto> Entries { get; } = [];

        public bool HasItem => Item is not null;

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if(query.TryGetValue(ItemIdKey, out var itemId) && itemId is int)
            {
                LoadCommand.Execute(itemId);
            }
        }

        [RelayCommand]
        private Task LoadAsync(int itemId) => RunAsync(async () =>
        {
            var item = await libraryApiService.GetAsync(itemId);

            if(item is null)
            {
                await GoToLoginAsync();
                return;
            }

            Item = item;

            var entries = await libraryApiService.GetEntriesAsync(itemId);

            if(entries is null)
            {
                await GoToLoginAsync();
                return;
            }

            Entries.Clear();

            foreach(var entry in entries)
            {
                Entries.Add(entry);
            }

            RefreshEntryCount();
        });

        [RelayCommand]
        private async Task ChooseStatusAsync()
        {
            if(Item is null)
            {
                return;
            }

            string[] statuses = [.. LibraryStatusOption.All.Select(option => option.Name)];

            var result = await Shell.Current.DisplayActionSheetAsync("Status", Cancel, null, statuses);

            if(result is null || result == Cancel)
            {
                return;
            }

            var selected = LibraryStatusOption.All.FirstOrDefault(option => option.Name == result);

            if(selected is null || selected.Status == Item.Status)
            {
                return;
            }

            await RunAsync(async () =>
            {
                var updated = await libraryApiService.UpdateStatusAsync(Item.Id, selected.Status);

                if(updated is null)
                {
                    await GoToLoginAsync();
                    return;
                }

                Item = updated;
                ShowMessage(MessageKind.Success, $"Status gewijzigd naar {selected.Name}.");
            });

        }

        [RelayCommand]
        private async Task AddEntryAsync()
        {
            string text = NewEntryText.Trim();

            if(Item is null || text.Length == 0)
            {
                return;
            }

            await RunAsync(async () =>
            {
                var entry = await libraryApiService.AddEntryAsync(Item.Id, text);

                if(entry is null)
                {
                    await GoToLoginAsync();
                    return;
                }

                Entries.Insert(0, entry);

                NewEntryText = string.Empty;
                RefreshEntryCount();
                ShowMessage(MessageKind.Success, "Stap toegevoegd aan je logboek.");
            });
        }

        /// <summary>
        /// Menu of one entry, shown when the user taps it.
        /// </summary>
        [RelayCommand]
        private async Task OpenEntryMenuAsync(ProgressEntryDto entry)
        {
            var choice = await Shell.Current.DisplayActionSheetAsync("Stap", Cancel, Delete, Edit);

            if (choice == Edit)
            {
                await EditEntryAsync(entry);
            }
            else if (choice == Delete)
            {
                await DeleteEntryAsync(entry);
            }
        }

        private async Task EditEntryAsync(ProgressEntryDto entry)
        {
            var text = await Shell.Current.DisplayPromptAsync(
                "Stap bewerken", string.Empty, "Opslaan", Cancel, maxLength: MaxEntryLength, initialValue: entry.Text);

            var newText = text?.Trim();

            if(string.IsNullOrWhiteSpace(newText) || newText == entry.Text)
            {
                return;
            }

            await RunAsync(async () =>
            {
                var updatedEntry = await libraryApiService.UpdateEntryAsync(entry.LibraryItemId, entry.Id, newText);

                if(updatedEntry is null)
                {
                    await GoToLoginAsync();
                    return;
                }

                var position = Entries.IndexOf(entry);

                Entries[position] = updatedEntry;

                ShowMessage(MessageKind.Success, "Stap gewijzigd.");
            });
        }

        private async Task DeleteEntryAsync(ProgressEntryDto entry)
        {
            var confirmed = await Shell.Current.DisplayAlertAsync("Stap verwijderen?", "Dit kan niet ongedaan gemaakt worden.", Delete, Cancel);

            if (!confirmed)
            {
                return;
            }

            await RunAsync(async () =>
            {
                var removed = await libraryApiService.RemoveEntryAsync(entry.LibraryItemId, entry.Id);

                if (!removed)
                {
                    await GoToLoginAsync();
                    return;
                }

                Entries.Remove(entry);
                RefreshEntryCount();
                ShowMessage(MessageKind.Success, "Stap verwijderd.");
            });
        }

        [RelayCommand]
        private async Task RemoveItemAsync()
        {
            if(Item is null)
            {
                return;
            }

            var confirmed = await Shell.Current.DisplayAlertAsync(
                "Game verwijderen?",
                $"{Item.Game.Name} en het logboek worden verwijderd uit je bibliotheek.",
                Delete, Cancel);

            if (!confirmed)
            {
                return;
            }

            await RunAsync(async () =>
            {
                var removed = await libraryApiService.RemoveAsync(Item.Id);

                if (!removed)
                {
                    await GoToLoginAsync();
                    return;
                }

                await GoBackAsync();
            });
        }

        [RelayCommand]
        private async Task OpenGameAsync()
        {
            if(Item is null)
            {
                return;
            }

            await Shell.Current.GoToAsync(nameof(GameDetailPage), new ShellNavigationQueryParameters { [GameDetailViewModel.GameIdKey] = Item.Game.Id });

        }

        [RelayCommand]
        private Task GoBackAsync() => Shell.Current.GoToAsync("..");

        private static Task GoToLoginAsync() => Shell.Current.GoToAsync($"//{nameof(LoginPage)}");

        private void RefreshEntryCount() => EntryCountText = Entries.Count switch
        {
            0 => "Nog geen stappen",
            1 => "1 stap",
            _ => $"{Entries.Count} stappen"
        };
    }
}