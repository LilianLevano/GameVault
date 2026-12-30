using System.Collections.ObjectModel;
using System.Globalization;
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
    /// Page of one game: details, DLCs, and buttons to add it to the library or the wishlist.
    /// Shell gives the game id through IQueryAttributable.
    /// </summary>
    public partial class GameDetailViewModel(
        IGameApiService gameApiService,
        ILibraryApiService libraryApiService,
        IWishlistApiService wishlistApiService) : BaseViewModel, IQueryAttributable
    {
        // Name of the navigation parameter, also used by the pages that open this one
        public const string GameIdKey = "gameId";

        private const int CollapsedLines = 6;
        private const int ExpandedLines = 1000;
        private const int LongDescriptionLength = 300;

        private static readonly CultureInfo Dutch = CultureInfo.GetCultureInfo("nl-BE");

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasGame), nameof(Title), nameof(GenresText), nameof(ReleasedText),
            nameof(RatingText), nameof(DescriptionText), nameof(IsDescriptionLong))]
        private GameDto? game;

        // True only after a successful call: "no DLCs" and "not loaded" are not the same
        [ObservableProperty]
        private bool hasNoDlcs;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(DescriptionToggleText))]
        private int descriptionMaxLines = CollapsedLines;

        public ObservableCollection<DlcDto> Dlcs { get; } = [];

        // Texts for the page, computed from Game
        public bool HasGame => Game is not null;
        public string Title => Game?.Name ?? "Game";
        public string GenresText => Game is { Genres.Count: > 0 } ? string.Join(", ", Game.Genres) : "Onbekend";
        public string ReleasedText => Game?.Released?.ToString("d MMM yyyy", Dutch) ?? "Onbekend";
        public string RatingText => Game?.Rating is { } rating ? $"{rating.ToString("0.0", Dutch)} / 5" : "Geen score";
        public string DescriptionText =>
            string.IsNullOrWhiteSpace(Game?.Description) ? "Geen beschrijving beschikbaar." : Game.Description;
        public bool IsDescriptionLong => Game?.Description?.Length > LongDescriptionLength;
        public string DescriptionToggleText => DescriptionMaxLines == CollapsedLines ? "Meer lezen" : "Minder lezen";

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue(GameIdKey, out var gameId) && gameId is int)
            {
                LoadCommand.Execute(gameId);
            }
        }

        [RelayCommand]
        private Task LoadAsync(int gameId) => RunAsync(async () =>
        {

            var game = await gameApiService.GetGameAsync(gameId);

            if (game is null)
            {
                await Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
                return;
            }

            Game = game;

            var dlcs = await gameApiService.GetDlcsAsync(gameId);

            if (dlcs is null)
            {
                await Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
                return;
            }

            Dlcs.Clear();

            foreach (var dlc in dlcs)
            {
                Dlcs.Add(dlc);
            }

            HasNoDlcs = Dlcs.Count == 0;
        });

        [RelayCommand]
        private async Task OpenDlcAsync(DlcDto dlc)
        {
            await Shell.Current.GoToAsync(nameof(GameDetailPage), new ShellNavigationQueryParameters { [GameIdKey] = dlc.Id });
        }

        [RelayCommand]
        private async Task AddToLibraryAsync()
        {
            if(Game is null)
            {
                return;
            }

            await RunAsync(async () =>
            {
                var response = await libraryApiService.AddAsync(Game.Id, LibraryStatus.Backlog);
                await ShowAddResultAsync(response, "bibliotheek");
            });
        }

        [RelayCommand]
        private async Task AddToWishlistAsync()
        {
            if (Game is null)
            {
                return;
            }

            await RunAsync(async () =>
            {
                var response = await wishlistApiService.AddAsync(Game.Id);
                await ShowAddResultAsync(response, "wishlist");
            });
        }

        /// <summary>
        /// Shows the result of both add buttons.
        /// </summary>
        private async Task ShowAddResultAsync(AddGameResult result, string listName)
        {
            switch (result)
            {
                case AddGameResult.Added:
                    ShowMessage(MessageKind.Success, $"{Title} is toegevoegd aan je {listName}.");
                    break;
                case AddGameResult.AlreadyInLibrary:
                    ShowMessage(MessageKind.Info, $"{Title} staat al in je bibliotheek.");
                    break;
                case AddGameResult.AlreadyOnWishlist:
                    ShowMessage(MessageKind.Info, $"{Title} staat al op je wishlist.");
                    break;
                case AddGameResult.SessionExpired:
                    await Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
                    return;
            }
        }

        [RelayCommand]
        private void ToggleDescription() =>
            DescriptionMaxLines = DescriptionMaxLines == CollapsedLines ? ExpandedLines : CollapsedLines;

        [RelayCommand]
        private Task GoBackAsync() => Shell.Current.GoToAsync("..");
    }
}