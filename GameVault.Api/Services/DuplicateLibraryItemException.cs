namespace GameVault.Api.Services
{
    /// <summary>
    /// Thrown when the game is already in the user's library. The controller turns it into a 409.
    /// </summary>
    public class DuplicateLibraryItemException(int gameId, Exception? innerException = null)
        : Exception($"Game {gameId} is alreay in the library.", innerException);
}
