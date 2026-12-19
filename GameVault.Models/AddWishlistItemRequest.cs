using System.ComponentModel.DataAnnotations;

namespace GameVault.Models
{
    /// <summary>
    /// Data sent by the app to add a game to the user's wishlist
    /// </summary>
    public record AddWishlistItemRequest(
        [Range(1, int.MaxValue)] int GameId);
    
}
