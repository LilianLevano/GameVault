namespace GameVault.App.Controls;


/// <summary>
/// Cover of a game, or a placeholder if the game has no image.
/// </summary>
public partial class GameCover : ContentView
{
    public static readonly BindableProperty ImageUrlProperty = BindableProperty.Create(
            nameof(ImageUrl), typeof(string), typeof(GameCover), null,
            propertyChanged: (bindable, _, newValue) => ((GameCover)bindable).ShowImage((string?)newValue));

	public string? ImageUrl
	{
		get => (string?)GetValue(ImageUrlProperty);
		set => SetValue(ImageUrlProperty, value);
	}
    public GameCover()
	{
		InitializeComponent();
	}

	private void ShowImage(string? url) => CoverImage.Source = Uri.TryCreate(url, UriKind.Absolute, out var uri)
		? new UriImageSource { Uri = uri, CacheValidity = TimeSpan.FromDays(7) } : null;
}