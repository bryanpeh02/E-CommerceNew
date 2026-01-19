using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_Commerce.Migrations
{
    /// <inheritdoc />
    public partial class addproductfo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transaction_Details_products_ProductsId",
                table: "Transaction_Details");

            migrationBuilder.DropColumn(
                name: "ProductID",
                table: "Transaction_Details");

            migrationBuilder.RenameColumn(
                name: "ProductsId",
                table: "Transaction_Details",
                newName: "ProductsID");

            migrationBuilder.RenameIndex(
                name: "IX_Transaction_Details_ProductsId",
                table: "Transaction_Details",
                newName: "IX_Transaction_Details_ProductsID");

            migrationBuilder.AddForeignKey(
                name: "FK_Transaction_Details_products_ProductsID",
                table: "Transaction_Details",
                column: "ProductsID",
                principalTable: "products",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transaction_Details_products_ProductsID",
                table: "Transaction_Details");

            migrationBuilder.RenameColumn(
                name: "ProductsID",
                table: "Transaction_Details",
                newName: "ProductsId");

            migrationBuilder.RenameIndex(
                name: "IX_Transaction_Details_ProductsID",
                table: "Transaction_Details",
                newName: "IX_Transaction_Details_ProductsId");

            migrationBuilder.AddColumn<int>(
                name: "ProductID",
                table: "Transaction_Details",
                type: "int",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Transaction_Details_products_ProductsId",
                table: "Transaction_Details",
                column: "ProductsId",
                principalTable: "products",
                principalColumn: "Id");
        }
    }
}
