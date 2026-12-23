using GameVault.Api.Data;
using GameVault.Api.Options;
using GameVault.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace GameVault.Api.Services
{
    /// <summary>
    /// Creates a demo account at startup, if it does not exists yet.
    /// </summary>
    public class DemoSeeder(GameVaultDbContext db, UserManager<ApplicationUser> userManager, IOptions<DemoSeedOptions> demoOptions, ILogger<DemoSeeder> logger)
    {
        private readonly DemoSeedOptions _demo = demoOptions.Value;

        public async Task SeedAsync()
        {
            // Without an email and a password in the configuration, no demo account is created
            if(string.IsNullOrWhiteSpace(_demo.Email) || string.IsNullOrWhiteSpace(_demo.Password))
            {
                logger.LogWarning("DemoSeed:Email or DemoSeed:Password is missing, no demo account created");
                return;
            }

            // The demo account was alreay created on a previous start
            if (await userManager.FindByEmailAsync(_demo.Email) is not null)
            {
                return;
            }

            await SeedGamesAsync();


            var user = new ApplicationUser
            {
                UserName = _demo.Email,
                Email = _demo.Email,
                FirstName = _demo.FirstName,
                LastName = _demo.LastName
            };

            var result = await userManager.CreateAsync(user, _demo.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    logger.LogError("Demo account not created: {error}", error.Description);
                }

                return;
            }

            await SeedLibraryAsync(user.Id);


            logger.LogInformation("Demo account {Email} created", user.Email);
        }

        /// <summary>
        /// Adds the demo games with their real RAWG ids, without calling RAWG.
        /// </summary>
        private async Task SeedGamesAsync()
        {
            // Old date on purpose: the cache is expired, so the first visit gets the full details and the DLC from RAWG
            var fetchedAt = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            var games = new List<Game>
            {
                new Game
                {
                    Id = 3328,
                    Name = "The Witcher 3: Wild Hunt",
                    ImageUrl = "https://media.rawg.io/media/games/618/618c2031a07bbff6b4f611f10b6bcdbc.jpg",
                    Released = new DateOnly(2015, 5, 18),
                    Genres = ["Action", "RPG"],
                    FetchedAt = fetchedAt
                },
                new Game
                {
                    Id = 13536,
                    Name = "Portal",
                    ImageUrl = "https://media.rawg.io/media/games/7fa/7fa0b586293c5861ee32490e953a4996.jpg",
                    Released = new DateOnly(2007, 10, 9),
                    Genres = ["Action", "Puzzle"],
                    FetchedAt = fetchedAt
                },
                new Game
                {
                    Id = 13537,
                    Name = "Half-Life 2",
                    ImageUrl = "https://media.rawg.io/media/games/b8c/b8c243eaa0fbac8115e0cdccac3f91dc.jpg",
                    Released = new DateOnly(2004, 11, 16),
                    Genres = ["Action", "Shooter"],
                    FetchedAt = fetchedAt
                },
                new Game
                {
                    Id = 4200,
                    Name = "Portal 2",
                    ImageUrl = "https://media.rawg.io/media/games/2ba/2bac0e87cf45e5b508f227d281c9252a.jpg",
                    Released = new DateOnly(2011, 4, 18),
                    Genres = ["Shooter", "Puzzle"],
                    FetchedAt = fetchedAt
                },
                new Game
                {
                    Id = 28,
                    Name = "Red Dead Redemption 2",
                    ImageUrl = "https://media.rawg.io/media/games/511/5118aff5091cb3efec399c808f8c598f.jpg",
                    Released = new DateOnly(2018, 10, 26),
                    Genres = ["Action"],
                    FetchedAt = fetchedAt
                }
            };

            foreach (var game in games)
            {
                // The game can already be in the cache if a user opened it before
                if (!await db.Games.AnyAsync(g => g.Id == game.Id))
                {
                    db.Games.Add(game);
                }
            }

            await db.SaveChangesAsync();
        }

        /// <summary>
        /// Fills the library, the progress log and the wishlist of the demo account.
        /// </summary>
        private async Task SeedLibraryAsync(string userId)
        {
            var now = DateTime.UtcNow;

            db.LibraryItems.AddRange(
                new LibraryItem
                {
                    UserId = userId,
                    GameId = 3328,
                    Status = LibraryStatus.Playing,
                    AddedAt = now.AddDays(-10),
                    UpdatedAt = now.AddDays(-1),
                    ProgressEntries =
                    [
                        new ProgressEntry
                        {
                            Text = "Finished the prologue in White Orchard.",
                            CreatedAt = now.AddDays(-8),
                            UpdatedAt = now.AddDays(-8)
                        },
                        new ProgressEntry
                        {
                            Text = "Arrived in Velen, looking for the Bloody Baron.",
                            CreatedAt = now.AddDays(-1),
                            UpdatedAt = now.AddDays(-1)
                        }
                    ]
                },
                new LibraryItem
                {
                    UserId = userId,
                    GameId = 13536,
                    Status = LibraryStatus.Completed,
                    AddedAt = now.AddDays(-30),
                    UpdatedAt = now.AddDays(-20)
                },
                new LibraryItem
                {
                    UserId = userId,
                    GameId = 13537,
                    Status = LibraryStatus.Backlog,
                    AddedAt = now.AddDays(-5),
                    UpdatedAt = now.AddDays(-5)
                });

            db.WishlistItems.AddRange(
                new WishlistItem { UserId = userId, GameId = 4200, AddedAt = now.AddDays(-4), UpdatedAt = now.AddDays(-4) },
                new WishlistItem { UserId = userId, GameId = 28, AddedAt = now.AddDays(-2), UpdatedAt = now.AddDays(-2) });

            await db.SaveChangesAsync();
        }
    }


    
}
