using System.ComponentModel.DataAnnotations;

namespace GameVault.Models
{
    /// <summary>
    /// Text sent by the app to create or edit a progress log entry
    /// </summary>
    public record ProgressEntryRequest(
        [Required, MaxLength(2000)] string Text);
    
}
