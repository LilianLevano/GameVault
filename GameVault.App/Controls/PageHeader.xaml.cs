using System.Windows.Input;
namespace GameVault.App.Controls;


/// <summary>
/// Page title with the short line under it
/// </summary>
public partial class PageHeader : ContentView
{
	public static readonly BindableProperty TitleProperty =
		BindableProperty.Create(
			nameof(Title), typeof(string), typeof(PageHeader), string.Empty, 
			propertyChanged: (bindable, _, newValue) => ((PageHeader)bindable).TitleLabel.Text = (string)newValue);

	public string Title
	{
		get => (string)GetValue(TitleProperty);
		set => SetValue(TitleProperty, value);
	}

	public static readonly BindableProperty BackCommandProperty =
		BindableProperty.Create(
			nameof(BackCommand), typeof(ICommand), typeof(PageHeader), null,
			propertyChanged: (bindable, _, newValue) =>
			((PageHeader)bindable).ShowBackButton((ICommand?)newValue));

	public ICommand? BackCommand
	{
		get => (ICommand?)GetValue(BackCommandProperty);
		set => SetValue(BackCommandProperty, value); 
	}

	private void ShowBackButton(ICommand? command)
	{
		BackButton.Command = command;
		BackButton.IsVisible = command is not null;
	}
	public PageHeader()
	{
		InitializeComponent();
	}
}