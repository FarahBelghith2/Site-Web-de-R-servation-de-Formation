using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace csWorkshop4.Migrations
{
    /// <inheritdoc />
    public partial class AddFormateurSalleToFormation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FormateurID",
                table: "Formations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SalleID",
                table: "Formations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Formateurs",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Formateurs", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Salles",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Capacite = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Salles", x => x.ID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Formations_FormateurID",
                table: "Formations",
                column: "FormateurID");

            migrationBuilder.CreateIndex(
                name: "IX_Formations_SalleID",
                table: "Formations",
                column: "SalleID");

            migrationBuilder.AddForeignKey(
                name: "FK_Formations_Formateurs_FormateurID",
                table: "Formations",
                column: "FormateurID",
                principalTable: "Formateurs",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Formations_Salles_SalleID",
                table: "Formations",
                column: "SalleID",
                principalTable: "Salles",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Formations_Formateurs_FormateurID",
                table: "Formations");

            migrationBuilder.DropForeignKey(
                name: "FK_Formations_Salles_SalleID",
                table: "Formations");

            migrationBuilder.DropTable(
                name: "Formateurs");

            migrationBuilder.DropTable(
                name: "Salles");

            migrationBuilder.DropIndex(
                name: "IX_Formations_FormateurID",
                table: "Formations");

            migrationBuilder.DropIndex(
                name: "IX_Formations_SalleID",
                table: "Formations");

            migrationBuilder.DropColumn(
                name: "FormateurID",
                table: "Formations");

            migrationBuilder.DropColumn(
                name: "SalleID",
                table: "Formations");
        }
    }
}
