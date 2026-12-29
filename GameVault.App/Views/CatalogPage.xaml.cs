using GameVault.App.ViewModels;

namespace GameVault.App.Views;

public partial class CatalogPage : ContentPage
{
	private readonly CatalogViewModel _viewModel;
	public CatalogPage(CatalogViewModel viewModel)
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