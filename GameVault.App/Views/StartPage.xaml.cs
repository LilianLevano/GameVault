using GameVault.App.ViewModels;

namespace GameVault.App.Views;

// First page of the app: visible while the token is read, then replaced by the tabs or the login page
public partial class StartPage : ContentPage
{
	private readonly StartViewModel _viewModel;
	public StartPage(StartViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = _viewModel = viewModel;
	}

    protected override void OnAppearing()
    {
        base.OnAppearing();

		// Dispatch: Shell first finishes opening this page, and only then navigates to the next one
		Dispatcher.Dispatch(() => _viewModel.StartCommand.Execute(null));
    }
}