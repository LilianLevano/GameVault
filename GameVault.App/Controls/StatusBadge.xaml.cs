using GameVault.App.Models;
using GameVault.Models;

namespace GameVault.App.Controls;

/// <summary>
/// Status of a game in the library
/// </summary>
public partial class StatusBadge : ContentView
{
	public static readonly BindableProperty StatusProperty = BindableProperty.Create(
		nameof(Status), typeof(LibraryStatus), typeof(StatusBadge), LibraryStatus.Backlog,
		propertyChanged: (bindable, _, _) => ((StatusBadge)bindable).Refresh()
		);

	public LibraryStatus Status
	{
		get => (LibraryStatus)GetValue(StatusProperty);
		set => SetValue(StatusProperty, value);
	}

	public StatusBadge()
	{
		InitializeComponent();
		Refresh();
	}

	private void Refresh()
	{
		NameLabel.Text = LibraryStatusOption.For(Status).Name;

		if(Application.Current?.Resources.TryGetValue($"Status{Status}", out var value) == true && value is Color color)
		{
			Dot.Color = color;
		}
	}
}