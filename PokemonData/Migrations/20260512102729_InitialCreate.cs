using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PokemonData.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Dresseurs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nom = table.Column<string>(type: "TEXT", nullable: false),
                    Ville = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dresseurs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Pokemons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nom = table.Column<string>(type: "TEXT", nullable: false),
                    Type = table.Column<string>(type: "TEXT", nullable: false),
                    Niveau = table.Column<int>(type: "INTEGER", nullable: false),
                    DresseurId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pokemons", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pokemons_Dresseurs_DresseurId",
                        column: x => x.DresseurId,
                        principalTable: "Dresseurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Dresseurs",
                columns: new[] { "Id", "Nom", "Ville" },
                values: new object[,]
                {
                    { 1, "Sacha", "Bourg Palette" },
                    { 2, "Ondine", "Azuria" },
                    { 3, "Pierre", "Argenta" }
                });

            migrationBuilder.InsertData(
                table: "Pokemons",
                columns: new[] { "Id", "DresseurId", "Niveau", "Nom", "Type" },
                values: new object[,]
                {
                    { 1, 1, 42, "Pikachu", "Électrik" },
                    { 2, 1, 50, "Dracaufeu", "Feu" },
                    { 3, 2, 35, "Stari", "Eau" },
                    { 4, 2, 28, "Psykokwak", "Eau" },
                    { 5, 3, 40, "Onix", "Roche" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Pokemons_DresseurId",
                table: "Pokemons",
                column: "DresseurId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Pokemons");

            migrationBuilder.DropTable(
                name: "Dresseurs");
        }
    }
}
