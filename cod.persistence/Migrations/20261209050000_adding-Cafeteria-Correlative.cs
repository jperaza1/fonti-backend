using Microsoft.EntityFrameworkCore.Migrations;

namespace cod.persistence.Migrations
{
    public partial class addingCafeteriaCorrelative : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CafeteriaId",
                schema: "data",
                table: "Correlatives",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Correlatives_CafeteriaId",
                schema: "data",
                table: "Correlatives",
                column: "CafeteriaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Correlatives_Cafeterias_CafeteriaId",
                schema: "data",
                table: "Correlatives",
                column: "CafeteriaId",
                principalSchema: "data",
                principalTable: "Cafeterias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Correlatives_Cafeterias_CafeteriaId",
                schema: "data",
                table: "Correlatives");

            migrationBuilder.DropIndex(
                name: "IX_Correlatives_CafeteriaId",
                schema: "data",
                table: "Correlatives");

            migrationBuilder.DropColumn(
                name: "CafeteriaId",
                schema: "data",
                table: "Correlatives");
        }
    }
}
