using GameVault.App.Services;
using GameVault.App.ViewModels;
using GameVault.App.Views;
using Microsoft.Extensions.Logging;

namespace GameVault.App;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		RemoveEntryUnderline();

		// Services 
		builder.Services.AddSingleton<ITokenStorage, TokenStorage>();
		builder.Services.AddTransient<AuthHeaderHandler>();

		// No AuthHeaderHandler here: login and register work without a token
		builder.Services.AddHttpClient<IAuthApiService, AuthApiService>(ConfigureApiClient);

		// Every protected API services gets the hanlder
		builder.Services.AddHttpClient<IProfileApiService, ProfileApiService>(ConfigureApiClient).AddHttpMessageHandler<AuthHeaderHandler>();
		builder.Services.AddHttpClient<IGameApiService, GameApiService>(ConfigureApiClient).AddHttpMessageHandler<AuthHeaderHandler>();
        builder.Services.AddHttpClient<ILibraryApiService, LibraryApiService>(ConfigureApiClient).AddHttpMessageHandler<AuthHeaderHandler>();
        builder.Services.AddHttpClient<IWishlistApiService, WishlistApiService>(ConfigureApiClient).AddHttpMessageHandler<AuthHeaderHandler>();


        // Pages with their ViewModel
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<RegisterPage>();
        builder.Services.AddTransient<RegisterViewModel>();
        builder.Services.AddTransient<StartPage>();
        builder.Services.AddTransient<StartViewModel>();
        builder.Services.AddTransient<ProfilePage>();
        builder.Services.AddTransient<ProfileViewModel>();
        builder.Services.AddTransient<CatalogPage>();
        builder.Services.AddTransient<CatalogViewModel>();
        builder.Services.AddTransient<GameDetailPage>();
        builder.Services.AddTransient<GameDetailViewModel>();
        builder.Services.AddTransient<LibraryPage>();
        builder.Services.AddTransient<LibraryViewModel>();
        builder.Services.AddTransient<LibraryItemPage>();
        builder.Services.AddTransient<LibraryItemViewModel>();
        builder.Services.AddTransient<WishlistPage>(); 
        builder.Services.AddTransient<WishlistViewModel>();
        builder.Services.AddTransient<EditProfilePage>();
        builder.Services.AddTransient<EditProfileViewModel>();





#if DEBUG
        builder.Logging.AddDebug();
#endif

		return builder.Build();
	}

    private static void ConfigureApiClient(HttpClient client)
    {
        client.BaseAddress = new Uri(ApiConfiguration.BaseUrl);
        client.Timeout = TimeSpan.FromSeconds(15);
    }

    // Android draws its own line under an Entry; our fields already have a border
    private static void RemoveEntryUnderline()
    {
#if ANDROID
        Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("NoUnderline", (handler, view) =>
            handler.PlatformView.BackgroundTintList =
                Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent));
#endif
    }
}
