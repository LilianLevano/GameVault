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
    /// Catalg tab: search by name, filter by genre, and load more results while scrolling
    /// </summary>
    public partial class CatalogViewModel(IGameApiService gameApiService) : BaseViewModel
    {
        private const int PageSize = 21;
        private const string AllGenres = "Alle genres";
        private const string Cancel = "Annuleren";

        // The search that is on the screen
        private string _currentSearch = string.Empty;
        private GenreOption? _currentGenre;
        private int _currentPage;
        private bool _hasNextPage;

        [ObservableProperty]
        private string searchText = string.Empty;
        [ObservableProperty]
        private string resultTitle = string.Empty;

        public ObservableCollection<GameDto> Games { get; } = [];

        [RelayCommand]
        private async Task LoadAsync()
        {
            if(Games.Count != 0)
            {
                return;
            }

            await LoadFirstPageAsync(_currentSearch, _currentGenre);
        }

        [RelayCommand]
        private async Task SearchAsync()
        {
            await LoadFirstPageAsync(SearchText.Trim(), _currentGenre);
        }

        partial void OnSearchTextChanged(string value)
        {
            if(string.IsNullOrEmpty(value) && _currentSearch.Length > 0)
            {
                SearchCommand.Execute(null);
            }
        }

        [RelayCommand]
        private async Task ChooseGenreAsync()
        {

            string[] genres = [AllGenres, .. GenreOption.All.Select(genre => genre.Name)];

            var result = await Shell.Current.DisplayActionSheetAsync("Genre", Cancel, null, genres);

            if(result is null || result == Cancel)
            {
                return;
            }

            GenreOption? genre = GenreOption.All.FirstOrDefault(genre => genre.Name == result);

            await LoadFirstPageAsync(_currentSearch, genre);
        }

        /// <summary>
        /// Starts a new search: empties the grid and loads page 1.
        /// </summary>
        private Task LoadFirstPageAsync(string search, GenreOption? genre) => RunAsync(async () =>
        {
            // Inside RunAsync: if another load is still busy, nothing changes at all
            _currentSearch = search;
            _currentGenre = genre;
            _hasNextPage = false;
            ResultTitle = BuildTitle();

            Games.Clear();

            var firstPageLoaded = await LoadPageAsync(1);

            if(firstPageLoaded && Games.Count == 0)
            {
                ShowMessage(MessageKind.Info, "Geen games gevonden.");
            }
        });

        [RelayCommand]
        private async Task LoadMoreAsync()
        {
            if (!_hasNextPage)
            {
                return;
            }

            await RunAsync(async () =>
            {
                await LoadPageAsync(_currentPage + 1);
            });
        }

        /// <summary>
        /// Gets one page and adds it to the grid. Returns false if the session is over.
        /// </summary>
        private async Task<bool> LoadPageAsync(int page)
        {
            string? genreSlug;

            if (_currentGenre is not null)
            {
                genreSlug = _currentGenre.Slug;
            }
            else if (_currentSearch.Length == 0)
            {
                genreSlug = GenreOption.Default.Slug;
            }
            else
            {
                genreSlug = null;
            }

            var result = await gameApiService.SearchGamesAsync(_currentSearch, genreSlug, page, PageSize);

            if (result is null)
            {
                await Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
                return false;
            }

            foreach (var game in result.Items)
            {
                Games.Add(game);
            }

            _currentPage = page;
            _hasNextPage = result.HasNextPage;
            return true;
        }

        [RelayCommand]
        private async Task OpenGameAsync(GameDto game)
        {
            await Shell.Current.GoToAsync(nameof(GameDetailPage), new ShellNavigationQueryParameters { [GameDetailViewModel.GameIdKey] = game.Id });
        }

        private string BuildTitle()
        {
            var hasSearch = _currentSearch.Length > 0;

            return (hasSearch, _currentGenre) switch
            {
                (true, null) => $"Resultaten voor \"{_currentSearch}\"",
                (true, { } genre) => $"\"{_currentSearch}\" in {genre.Name}",
                (false, null) => $"In de kijker: {GenreOption.Default.Name}",
                (false, { } genre) => genre.Name
            };
        }
    }
}
