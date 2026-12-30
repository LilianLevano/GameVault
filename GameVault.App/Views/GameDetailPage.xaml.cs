using GameVault.App.ViewModels;

namespace GameVault.App.Views;

public partial class GameDetailPage : ContentPage
{
	public GameDetailPage(GameDetailViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}