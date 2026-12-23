using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GameVault.Models
{
    /// <summary>
    /// Query string parameters of the game search
    /// At least on of Search and Genre is required
    /// </summary>
    public class GameSearchRequest : IValidatableObject
    {
        [MaxLength(100)]
        public string? Search { get; set; }

        // RAWG slug of the genre (bv. "action", "role-playing-games-rpg"
        [MaxLength(50)]
        [RegularExpression("^[a-z0-9-]+$", ErrorMessage = "Genre must be a slug: lowercase letters, digits and hyphens only.")]
        public string? Genre { get; set; }

        [Range(1, int.MaxValue)]
        public int Page { get; set; } = 1;

        // Max by Rawg = 40 per page
        [Range(1, 40)]
        public int PageSize { get; set; } = 20;

        // Rule on two properties at once: an attribute only sees one property
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if(string.IsNullOrWhiteSpace(Search) && string.IsNullOrWhiteSpace(Genre))
            {
                yield return new ValidationResult("Search or Genre is required.", [nameof(Search), nameof(Genre)]);
            }
        }
    }


}
