using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace csWorkshop4.Migrations
{
    /// <inheritdoc />
    public partial class MakeFormationNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Etudiants_Formations_FormationID",
                table: "Etudiants");

            migrationBuilder.AlterColumn<int>(
                name: "Capacite",
                table: "Salles",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Prix",
                table: "Formations",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "DureeJours",
                table: "Formations",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FormationID",
                table: "Etudiants",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Etudiants_Formations_FormationID",
                table: "Etudiants",
                column: "FormationID",
                principalTable: "Formations",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Etudiants_Formations_FormationID",
                table: "Etudiants");

            migrationBuilder.AlterColumn<int>(
                name: "Capacite",
                table: "Salles",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "Prix",
                table: "Formations",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<int>(
                name: "DureeJours",
                table: "Formations",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "FormationID",
                table: "Etudiants",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Etudiants_Formations_FormationID",
                table: "Etudiants",
                column: "FormationID",
                principalTable: "Formations",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
