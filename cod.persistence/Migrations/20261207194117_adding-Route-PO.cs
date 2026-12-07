using Microsoft.EntityFrameworkCore.Migrations;

namespace cod.persistence.Migrations
{
    public partial class addingRoutePO : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RouteId",
                schema: "operation",
                table: "PurchaseOrders",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_RouteId",
                schema: "operation",
                table: "PurchaseOrders",
                column: "RouteId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrders_Routes_RouteId",
                schema: "operation",
                table: "PurchaseOrders",
                column: "RouteId",
                principalSchema: "data",
                principalTable: "Routes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrders_Routes_RouteId",
                schema: "operation",
                table: "PurchaseOrders");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseOrders_RouteId",
                schema: "operation",
                table: "PurchaseOrders");

            migrationBuilder.DropColumn(
                name: "RouteId",
                schema: "operation",
                table: "PurchaseOrders");
        }
    }
}
