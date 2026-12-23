using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GameVault.Api.Data
{
    /// <summary>
    /// EF Core database context, including the ASP .NET Core Identity tables.
    /// </summary>
    public class GameVaultDbContext(DbContextOptions<GameVaultDbContext> options)
        : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Game> Games { get; set; }
        public DbSet<Dlc> Dlcs { get; set; }
        public DbSet<LibraryItem> LibraryItems { get; set; }
        public DbSet<WishlistItem> WishlistItems { get; set; }
        public DbSet<ProgressEntry> ProgressEntries { get; set; }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            // Applies to every DateTime of every entity. The column type does not change, so no migration is needed
            configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Identity configures its own tables (keys, indexes) here, so it must run first
            base.OnModelCreating(builder);

            // A DLC can belong to several games, and a game has several DLC -- Many-To-Many
            builder.Entity<Game>()
                .HasMany(g => g.Dlcs)
                .WithMany(d => d.Games)
                .UsingEntity(j => j.ToTable("GameDlcs"));

            builder.Entity<LibraryItem>(entity =>
            {
                // Deleting a user deletes their library
                entity.HasOne(li => li.User)
                .WithMany()
                .HasForeignKey(li => li.UserId)
                .OnDelete(DeleteBehavior.Cascade);

                // A cached game cannot be deleted while it is still in a library
                entity.HasOne(li => li.Game)
                .WithMany()
                .HasForeignKey(li => li.GameId)
                .OnDelete(DeleteBehavior.Restrict);

                // A game appears only once in a user's library
                entity.HasIndex(li => new { li.UserId, li.GameId }).IsUnique();

                // Stored as text so the data stays readable and safe if the enum changes
                entity.Property(li => li.Status).HasConversion<string>();

            });

            builder.Entity<WishlistItem>(entity =>
            {
                entity.HasOne(wi => wi.User)
                .WithMany()
                .HasForeignKey(wi => wi.UserId)
                .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(wi => wi.Game)
                .WithMany()
                .HasForeignKey(wi => wi.GameId)
                .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(wi => new { wi.UserId, wi.GameId }).IsUnique();

            });

            // Deleting a library item deletes its progress log
            builder.Entity<ProgressEntry>()
                .HasOne(pe => pe.LibraryItem)
                .WithMany(li => li.ProgressEntries)
                .HasForeignKey(pe => pe.LibraryItemId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
