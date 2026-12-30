using GameVault.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameVault.App.Models
{
    /// <summary>
    /// A library status with the name shown to the user
    /// </summary>
    public record LibraryStatusOption(string Name, LibraryStatus Status)
    {
        public static readonly IReadOnlyList<LibraryStatusOption> All =
            [
            new("Nog te beginnen", LibraryStatus.Backlog),
            new("Bezig", LibraryStatus.Playing),
            new("Uitgespeeld", LibraryStatus.Completed),
            new("Gestopt", LibraryStatus.Dropped)
            ];

        public static LibraryStatusOption For(LibraryStatus status) => All.First(option => option.Status == status);
    }
}
