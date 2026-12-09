using Microsoft.EntityFrameworkCore.Migrations;

namespace cod.persistence.Migrations
{
    public partial class addingElectronicInvoice : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "UsesElectronicInvoice",
                schema: "data",
                table: "Cafeterias",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "DocumentId",
                schema: "finance",
                table: "saleInvoices",
                type: "int",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UsesElectronicInvoice",
                schema: "data",
                table: "Cafeterias");

            migrationBuilder.DropColumn(
                name: "DocumentId",
                schema: "finance",
                table: "saleInvoices");
        }
    }
}
