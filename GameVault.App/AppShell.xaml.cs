namespace GameVault.App;

using GameVault.App.Views;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
        // RegisterPage opens on top of LoginPage, so it is a route and not an item of the Shell
        Routing.RegisterRoute(nameof(RegisterPage), typeof(RegisterPage));
        Routing.RegisterRoute(nameof(GameDetailPage), typeof(GameDetailPage));
        Routing.RegisterRoute(nameof(LibraryItemPage), typeof(LibraryItemPage));
        Routing.RegisterRoute(nameof(EditProfilePage), typeof(EditProfilePage));
    }
}
