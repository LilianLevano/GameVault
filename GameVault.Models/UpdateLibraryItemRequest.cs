using System.ComponentModel.DataAnnotations;

namespace GameVault.Models
{
    /// <summary>
    /// Data sent by the app to change the status of a library item
    /// </summary>
    public record UpdateLibraryItemRequest(
        [EnumDataType(typeof(LibraryStatus))] LibraryStatus Status);
    
}
