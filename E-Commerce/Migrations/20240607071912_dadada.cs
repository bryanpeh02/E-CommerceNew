using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_Commerce.Migrations
{
    /// <inheritdoc />
    public partial class dadada : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_cart_Customers_CustomersId",
                table: "cart");

            migrationBuilder.RenameColumn(
                name: "ID",
                table: "seller",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "CustomersId",
                table: "cart",
                newName: "CustomersID");

            migrationBuilder.RenameIndex(
                name: "IX_cart_CustomersId",
                table: "cart",
                newName: "IX_cart_CustomersID");

            migrationBuilder.AddForeignKey(
                name: "FK_cart_Customers_CustomersID",
                table: "cart",
                column: "CustomersID",
                principalTable: "Customers",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_cart_Customers_CustomersID",
                table: "cart");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "seller",
                newName: "ID");

            migrationBuilder.RenameColumn(
                name: "CustomersID",
                table: "cart",
                newName: "CustomersId");

            migrationBuilder.RenameIndex(
                name: "IX_cart_CustomersID",
                table: "cart",
                newName: "IX_cart_CustomersId");

            migrationBuilder.AddForeignKey(
                name: "FK_cart_Customers_CustomersId",
                table: "cart",
                column: "CustomersId",
                principalTable: "Customers",
                principalColumn: "ID");
        }
    }
}
