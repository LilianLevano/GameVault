using GameVault.App.ViewModels;

namespace GameVault.App.Views;

public partial class WishlistPage : ContentPage
{
	private readonly WishlistViewModel _viewModel;
	public WishlistPage(WishlistViewModel viewModel)
	{
		InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }


    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.LoadCommand.Execute(null);
    }
}