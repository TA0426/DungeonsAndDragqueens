using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DungeonsAndDragqueens.Migrations
{
    /// <inheritdoc />
    public partial class SyncModelAfterCascadeDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_CharacterMonsterProgress_MonsterId",
                table: "CharacterMonsterProgress",
                column: "MonsterId");

            migrationBuilder.CreateIndex(
                name: "IX_CharacterInventoryItems_ArmorId",
                table: "CharacterInventoryItems",
                column: "ArmorId");

            migrationBuilder.CreateIndex(
                name: "IX_CharacterInventoryItems_SwordId",
                table: "CharacterInventoryItems",
                column: "SwordId");

            migrationBuilder.AddForeignKey(
                name: "FK_CharacterInventoryItems_Armors_ArmorId",
                table: "CharacterInventoryItems",
                column: "ArmorId",
                principalTable: "Armors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CharacterInventoryItems_Swords_SwordId",
                table: "CharacterInventoryItems",
                column: "SwordId",
                principalTable: "Swords",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CharacterMonsterProgress_StoreMonsters_MonsterId",
                table: "CharacterMonsterProgress",
                column: "MonsterId",
                principalTable: "StoreMonsters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CharacterInventoryItems_Armors_ArmorId",
                table: "CharacterInventoryItems");

            migrationBuilder.DropForeignKey(
                name: "FK_CharacterInventoryItems_Swords_SwordId",
                table: "CharacterInventoryItems");

            migrationBuilder.DropForeignKey(
                name: "FK_CharacterMonsterProgress_StoreMonsters_MonsterId",
                table: "CharacterMonsterProgress");

            migrationBuilder.DropIndex(
                name: "IX_CharacterMonsterProgress_MonsterId",
                table: "CharacterMonsterProgress");

            migrationBuilder.DropIndex(
                name: "IX_CharacterInventoryItems_ArmorId",
                table: "CharacterInventoryItems");

            migrationBuilder.DropIndex(
                name: "IX_CharacterInventoryItems_SwordId",
                table: "CharacterInventoryItems");
        }
    }
}
