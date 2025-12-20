using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Back_U2_W3_D5_Evento.Migrations
{
    /// <inheritdoc />
    public partial class bigliettiGratis : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Biglietti_Eventi_EventoId",
                table: "Biglietti");

            migrationBuilder.RenameColumn(
                name: "DataAcquisto",
                table: "Biglietti",
                newName: "CreatedAt");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "Biglietti",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddForeignKey(
                name: "FK_Biglietti_Eventi_EventoId",
                table: "Biglietti",
                column: "EventoId",
                principalTable: "Eventi",
                principalColumn: "EventoId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Biglietti_Eventi_EventoId",
                table: "Biglietti");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Biglietti",
                newName: "DataAcquisto");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "Biglietti",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Biglietti_Eventi_EventoId",
                table: "Biglietti",
                column: "EventoId",
                principalTable: "Eventi",
                principalColumn: "EventoId");
        }
    }
}
