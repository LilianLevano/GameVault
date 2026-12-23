using System.Text.Json.Serialization;

namespace GameVault.Models
{
    /// <summary>
    /// Where the user stands with a game in their library. 
    /// Written as text in the JSON ("Playing"), both in the API and in the app?
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter<LibraryStatus>))]
    public enum LibraryStatus
    {
        Backlog,
        Playing,
        Completed,
        Dropped
    }
}
