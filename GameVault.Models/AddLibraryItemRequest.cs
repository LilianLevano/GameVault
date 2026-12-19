using System.ComponentModel.DataAnnotations;

namespace GameVault.Models
{
    /// <summary>
    /// Data sent by the app to add a game to the user's library
    /// </summary>
    public record AddLibraryItemRequest(
        [Range(1, int.MaxValue)] int GameId,
        [EnumDataType(typeof(LibraryStatus))] LibraryStatus Status);
    
   
}
