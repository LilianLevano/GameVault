using Microsoft.Extensions.DependencyInjection;

namespace GameVault.App;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
        // GameVault only has a dark design
        UserAppTheme = AppTheme.Dark;
    }

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell());
	}
}