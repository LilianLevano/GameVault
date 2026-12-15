using System.Net.Http.Json;
using GameVault.Models;

namespace GameVault.App;

public partial class MainPage : ContentPage
{
    // Temporary connectivity test; replaced by a proper API client later.
    // The Android emulator reaches the host machine's localhost via 10.0.2.2.
    private static readonly HttpClient Http = new()
    {
        BaseAddress = new Uri(DeviceInfo.Platform == DevicePlatform.Android
            ? "http://10.0.2.2:5081/"
            : "http://localhost:5081/")
    };

    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnPingClicked(object? sender, EventArgs e)
    {
        try
        {
            var ping = await Http.GetFromJsonAsync<PingResponse>("api/ping");
            ResultLabel.Text = $"{ping?.Message} ({ping?.ServerTime:HH:mm:ss} UTC)";
        }
        catch (Exception ex)
        {
            ResultLabel.Text = $"Fout: {ex.Message}";
        }
    }
}