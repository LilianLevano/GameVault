using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GameVault.Models
{
    /// <summary>
    /// Query string parameters of the game search
    /// </summary>
    public class GameSearchRequest
    {
        [Required, MaxLength(100)]
        public string Search { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int Page { get; set; } = 1;

        // Max by Rawg = 40 per page
        [Range(1, 40)]
        public int PageSize { get; set; } = 20;
    }
}
