using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GameVault.Api.Data
{
    /// <summary>
    /// Additional content coming from the RAWG "additions" endpoint.
    /// Id is the RAWG id. A DLC can belong to several games (e.g. original and definitive edition).
    /// </summary>
    public class Dlc
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }
     
        [MaxLength(200)]
        public required string Name { get; set; }

        [MaxLength(500)]
        public string? ImageUrl { get; set; }

        public DateOnly? Released { get; set; }

        public List<Game> Games { get; set; } = [];
    }
}
