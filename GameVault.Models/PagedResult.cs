using System;
using System.Collections.Generic;
using System.Text;

namespace GameVault.Models
{
    /// <summary>
    /// One page of results, with wat the app needs to load the next page
    /// </summary>
    public record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount, int Page, int PageSize)
    {
        // Lets the app know if it should load more results when scrolling
        public bool HasNextPage => Page * PageSize < TotalCount;
    }
}
