namespace GameVault.Api.Services
{
    /// <summary>
    /// Thrown when the game is aleady on the user's wishlist. The controller turn it into a 409
    /// </summary>
    public class DuplicateWishlistItemException(int gameId, Exception? innerException = null)
        : Exception($"Game {gameId} is already on the wishlist.", innerException);
    
}
