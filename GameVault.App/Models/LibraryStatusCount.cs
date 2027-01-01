using GameVault.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameVault.App.Models
{
    /// <summary>
    /// How many games of the library have this status.
    /// </summary>
    public record LibraryStatusCount(LibraryStatus Status, int Count);
    
}
