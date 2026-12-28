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
	public PageHeader()
	{
		InitializeComponent();
	}
}