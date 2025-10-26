using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace csWorkshop4.Migrations
{
    /// <inheritdoc />
    public partial class AddCascadeDeleteToFormation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Etudiants_Formations_FormationID",
                table: "Etudiants");

            migrationBuilder.AddForeignKey(
                name: "FK_Etudiants_Formations_FormationID",
                table: "Etudiants",
                column: "FormationID",
                principalTable: "Formations",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Etudiants_Formations_FormationID",
                table: "Etudiants");

            migrationBuilder.AddForeignKey(
                name: "FK_Etudiants_Formations_FormationID",
                table: "Etudiants",
                column: "FormationID",
                principalTable: "Formations",
                principalColumn: "ID");
        }
    }
}
