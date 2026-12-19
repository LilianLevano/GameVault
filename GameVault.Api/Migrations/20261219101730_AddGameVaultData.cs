using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GameVault.Api.Migrations;

/// <inheritdoc />
public partial class _20261219101730_AddGameVaultData : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Dlcs",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                ImageUrl = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                Released = table.Column<DateOnly>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Dlcs", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Games",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                ImageUrl = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                Released = table.Column<DateOnly>(type: "TEXT", nullable: true),
                Rating = table.Column<double>(type: "REAL", nullable: true),
                Genres = table.Column<string>(type: "TEXT", nullable: false),
                FetchedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Games", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "GameDlcs",
            columns: table => new
            {
                DlcsId = table.Column<int>(type: "INTEGER", nullable: false),
                GamesId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GameDlcs", x => new { x.DlcsId, x.GamesId });
                table.ForeignKey(
                    name: "FK_GameDlcs_Dlcs_DlcsId",
                    column: x => x.DlcsId,
                    principalTable: "Dlcs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_GameDlcs_Games_GamesId",
                    column: x => x.GamesId,
                    principalTable: "Games",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "LibraryItems",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                UserId = table.Column<string>(type: "TEXT", nullable: false),
                GameId = table.Column<int>(type: "INTEGER", nullable: false),
                Status = table.Column<string>(type: "TEXT", nullable: false),
                AddedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LibraryItems", x => x.Id);
                table.ForeignKey(
                    name: "FK_LibraryItems_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_LibraryItems_Games_GameId",
                    column: x => x.GameId,
                    principalTable: "Games",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "WishlistItems",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                UserId = table.Column<string>(type: "TEXT", nullable: false),
                GameId = table.Column<int>(type: "INTEGER", nullable: false),
                AddedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WishlistItems", x => x.Id);
                table.ForeignKey(
                    name: "FK_WishlistItems_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_WishlistItems_Games_GameId",
                    column: x => x.GameId,
                    principalTable: "Games",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ProgressEntries",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                LibraryItemId = table.Column<int>(type: "INTEGER", nullable: false),
                Text = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProgressEntries", x => x.Id);
                table.ForeignKey(
                    name: "FK_ProgressEntries_LibraryItems_LibraryItemId",
                    column: x => x.LibraryItemId,
                    principalTable: "LibraryItems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_GameDlcs_GamesId",
            table: "GameDlcs",
            column: "GamesId");

        migrationBuilder.CreateIndex(
            name: "IX_LibraryItems_GameId",
            table: "LibraryItems",
            column: "GameId");

        migrationBuilder.CreateIndex(
            name: "IX_LibraryItems_UserId_GameId",
            table: "LibraryItems",
            columns: new[] { "UserId", "GameId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ProgressEntries_LibraryItemId",
            table: "ProgressEntries",
            column: "LibraryItemId");

        migrationBuilder.CreateIndex(
            name: "IX_WishlistItems_GameId",
            table: "WishlistItems",
            column: "GameId");

        migrationBuilder.CreateIndex(
            name: "IX_WishlistItems_UserId_GameId",
            table: "WishlistItems",
            columns: new[] { "UserId", "GameId" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "GameDlcs");

        migrationBuilder.DropTable(
            name: "ProgressEntries");

        migrationBuilder.DropTable(
            name: "WishlistItems");

        migrationBuilder.DropTable(
            name: "Dlcs");

        migrationBuilder.DropTable(
            name: "LibraryItems");

        migrationBuilder.DropTable(
            name: "Games");
    }
}
