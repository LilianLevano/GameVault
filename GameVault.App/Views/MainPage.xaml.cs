using GameVault.App.ViewModels;

namespace GameVault.App.Views;

// Temporary home page; replaced by the tabs (catalog, library, wishlist, profile) in the next task.
public partial class MainPage : ContentPage
{
    private readonly MainViewModel _viewModel;

    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    // Shell keeps this page alive, so the profile is loaded again each time the page appears
    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.LoadProfileCommand.Execute(null);
    }
}