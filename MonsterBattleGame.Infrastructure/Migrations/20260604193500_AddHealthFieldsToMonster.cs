using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MonsterBattleGame.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddHealthFieldsToMonster : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Health",
                table: "Monsters",
                newName: "MaxHealth");

            migrationBuilder.AddColumn<int>(
                name: "CurrentHealth",
                table: "Monsters",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.InsertData(
                table: "Monsters",
                columns: new[] { "Id", "AttackPower", "CurrentHealth", "MaxHealth", "Name", "Type" },
                values: new object[,]
                {
                    { 1, 25, 100, 100, "Fire Dragon", 0 },
                    { 2, 20, 100, 100, "Water Serpent", 1 },
                    { 3, 22, 100, 100, "Grass Golem", 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Monsters",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Monsters",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Monsters",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DropColumn(
                name: "CurrentHealth",
                table: "Monsters");

            migrationBuilder.RenameColumn(
                name: "MaxHealth",
                table: "Monsters",
                newName: "Health");
        }
    }
}
