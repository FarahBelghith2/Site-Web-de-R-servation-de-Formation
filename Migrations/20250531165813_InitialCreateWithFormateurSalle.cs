using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace csWorkshop4.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateWithFormateurSalle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Formations_Formateurs_FormateurID",
                table: "Formations");

            migrationBuilder.AlterColumn<int>(
                name: "FormateurID",
                table: "Formations",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Formations_Formateurs_FormateurID",
                table: "Formations",
                column: "FormateurID",
                principalTable: "Formateurs",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Formations_Formateurs_FormateurID",
                table: "Formations");

            migrationBuilder.AlterColumn<int>(
                name: "FormateurID",
                table: "Formations",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Formations_Formateurs_FormateurID",
                table: "Formations",
                column: "FormateurID",
                principalTable: "Formateurs",
                principalColumn: "ID");
        }
    }
}
