using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DungeonsAndDragqueens.Migrations
{
    /// <inheritdoc />
    public partial class AddCharacterCascadeDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_CharacterMonsterProgress_CharacterId",
                table: "CharacterMonsterProgress",
                column: "CharacterId");

            migrationBuilder.CreateIndex(
                name: "IX_CharacterLootOffers_CharacterId",
                table: "CharacterLootOffers",
                column: "CharacterId");

            migrationBuilder.CreateIndex(
                name: "IX_CharacterInventoryItems_CharacterId",
                table: "CharacterInventoryItems",
                column: "CharacterId");

            migrationBuilder.AddForeignKey(
                name: "FK_CharacterDungeonProgress_Characters_CharacterId",
                table: "CharacterDungeonProgress",
                column: "CharacterId",
                principalTable: "Characters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CharacterInventoryItems_Characters_CharacterId",
                table: "CharacterInventoryItems",
                column: "CharacterId",
                principalTable: "Characters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CharacterLootOffers_Characters_CharacterId",
                table: "CharacterLootOffers",
                column: "CharacterId",
                principalTable: "Characters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CharacterMonsterProgress_Characters_CharacterId",
                table: "CharacterMonsterProgress",
                column: "CharacterId",
                principalTable: "Characters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CharacterDungeonProgress_Characters_CharacterId",
                table: "CharacterDungeonProgress");

            migrationBuilder.DropForeignKey(
                name: "FK_CharacterInventoryItems_Characters_CharacterId",
                table: "CharacterInventoryItems");

            migrationBuilder.DropForeignKey(
                name: "FK_CharacterLootOffers_Characters_CharacterId",
                table: "CharacterLootOffers");

            migrationBuilder.DropForeignKey(
                name: "FK_CharacterMonsterProgress_Characters_CharacterId",
                table: "CharacterMonsterProgress");

            migrationBuilder.DropIndex(
                name: "IX_CharacterMonsterProgress_CharacterId",
                table: "CharacterMonsterProgress");

            migrationBuilder.DropIndex(
                name: "IX_CharacterLootOffers_CharacterId",
                table: "CharacterLootOffers");

            migrationBuilder.DropIndex(
                name: "IX_CharacterInventoryItems_CharacterId",
                table: "CharacterInventoryItems");
        }
    }
}
