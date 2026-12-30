using GameVault.App.ViewModels;

namespace GameVault.App.Views;

public partial class LibraryItemPage : ContentPage
{
    public LibraryItemPage(LibraryItemViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}