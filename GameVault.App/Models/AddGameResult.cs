using System;
using System.Collections.Generic;
using System.Text;

namespace GameVault.App.Models
{
    /// <summary>
    /// Result of adding a game to the library or the wishlist
    /// </summary>
    public enum AddGameResult
    {
        Added,
        AlreadyInLibrary,
        AlreadyOnWishlist,
        SessionExpired
    }
}
