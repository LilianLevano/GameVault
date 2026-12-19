using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GameVault.Api.Data
{
    /// <summary>
    /// Represents a game.
    /// </summary>
    public class Game
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }

        [MaxLength(200)]
        public required string Name { get; set; }

        public string? Description { get; set; }

        [MaxLength(500)]
        public string? ImageUrl { get; set; }

        public DateOnly? Released { get; set; }

        public double? Rating { get; set; }

        public List<string> Genres { get; set; } = [];


        /// <summary>
        /// When the game (and its DLC) was last fetched from RAWG, to know when the cache it too old.
        ///</summary>
        public DateTime FetchedAt { get; set; }

        public List<Dlc> Dlcs { get; set; } = [];
    }
}
