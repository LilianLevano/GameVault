using System;
using System.Collections.Generic;
using System.Text;

namespace GameVault.App.Models
{
    /// <summary>
    /// A genre of the filter: Name is shown to the user, Slug is what the API expects
    /// </summary>
    public record GenreOption(string Name, string Slug)
    {
        public static readonly GenreOption Default = new("Action", "action");

        public static readonly IReadOnlyList<GenreOption> All =
                [
                Default,
                new("Adventure", "adventure"),
                new("Arcade", "arcade"),
                new("Board Games", "board-games"),
                new("Card", "card"),
                new("Casual", "casual"),
                new("Educational", "educational"),
                new("Family", "family"),
                new("Fighting", "fighting"),
                new("Indie", "indie"),
                new("Massively Multiplayer", "massively-multiplayer"),
                new("Platformer", "platformer"),
                new("Puzzle", "puzzle"),
                new("Racing", "racing"),
                new("RPG", "role-playing-games-rpg"),
                new("Shooter", "shooter"),
                new("Simulation", "simulation"),
                new("Sports", "sports"),
                new("Strategy", "strategy")
            ];
    }
}
