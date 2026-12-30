using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameVault.App.Models;
using GameVault.App.Services;
using GameVault.App.Views;
using GameVault.Models;
using System.Collections.ObjectModel;
using static Java.Util.Jar.Attributes;

namespace GameVault.App.ViewModels
{
    /// <summary>
    /// Library tab: the games of the user, with search and a filter on status, both done in memory.
    /// </summary>
    public partial class LibraryViewModel(ILibraryApiService libraryApiService) : BaseViewModel
    {
        private const string AllStatuses = "Alle statussen";
        private const string Cancel = "Annuleren";

        // Everything the API returned. null = not loaded, which is not the same as an empty library
        private List<LibraryItemDto>? _allItems;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(ShowLatest))]
        private string searchText = string.Empty;

        // null = no filter
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(ShowLatest), nameof(ListTitle))]
        private LibraryStatusOption? selectedStatus;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(ShowLatest))]
        private LibraryItemDto? latestItem;

        [ObservableProperty]
        private string emptyText = string.Empty;

        /// <summary>
        /// The games on the screen: _allItems after the search and the filter
        /// </summary>
        public ObservableCollection<LibraryItemDto> Items { get; } = [];

        public bool ShowLatest => LatestItem is not null && SelectedStatus is null && string.IsNullOrWhiteSpace(SearchText);
        public string ListTitle => SelectedStatus?.Name ?? "Alle games";

        [RelayCommand]
        private Task LoadAsync() => RunAsync(async () =>
        {
            _allItems = null;
            LatestItem = null;
            ShowItems();

            var items = await libraryApiService.GetAllAsync();
            if(items is null)
            {
                await Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
                return;
            }

            _allItems = items;
            LatestItem = items.FirstOrDefault();
            ShowItems();
        });

        /// <summary>
        /// Fills the list with the games that match the search and the filter. No call to the API.
        /// </summary>
        private void ShowItems()
        {
            Items.Clear();
            EmptyText = string.Empty;
            
            if(_allItems is null)
            {
                return;
            }

            string search = SearchText.Trim();

            foreach (var item in _allItems)
            {
                var matchesStatus = SelectedStatus is null || item.Status == SelectedStatus.Status;
                var matchesName = search.Length == 0 || item.Game.Name.Contains(search, StringComparison.OrdinalIgnoreCase);

                if(matchesStatus && matchesName)
                {
                    Items.Add(item);
                }
            }

            if(Items.Count == 0)
            {
                EmptyText = _allItems.Count == 0
                    ? "Je bibliotheek is nog leeg. Voeg een game toe vanuit de catalogus."
                    : "Geen games gevonden.";
            }
        }

        // Called by the generated code each time SearchText changes
        partial void OnSearchTextChanged(string value)
        {
            ShowItems();
        }

        [RelayCommand]
        private async Task ChooseStatusAsync()
        {
            string[] statuses = [AllStatuses, .. LibraryStatusOption.All.Select(option => option.Name)];

            var result = await Shell.Current.DisplayActionSheetAsync("Status", Cancel, null, statuses);

            if (result is null || result == Cancel)
            {
                return;
            }

            // "Alle statussen" is not in the list, so it gives null: no filter
            SelectedStatus = LibraryStatusOption.All.FirstOrDefault(option => option.Name == result);
            ShowItems();
        }

        [RelayCommand]
        private async Task OpenItemAsync(LibraryItemDto item)
        {
            await Shell.Current.GoToAsync(nameof(GameDetailPage), new ShellNavigationQueryParameters { [GameDetailViewModel.GameIdKey] = item.Game.Id});
        }
    }
}