using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_Commerce.Migrations
{
    /// <inheritdoc />
    public partial class dadasdsad : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "ProductID",
                table: "Transaction_Details",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "ProductsId",
                table: "Transaction_Details",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_Details_ProductsId",
                table: "Transaction_Details",
                column: "ProductsId");

            migrationBuilder.AddForeignKey(
                name: "FK_Transaction_Details_products_ProductsId",
                table: "Transaction_Details",
                column: "ProductsId",
                principalTable: "products",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transaction_Details_products_ProductsId",
                table: "Transaction_Details");

            migrationBuilder.DropIndex(
                name: "IX_Transaction_Details_ProductsId",
                table: "Transaction_Details");

            migrationBuilder.DropColumn(
                name: "ProductsId",
                table: "Transaction_Details");

            migrationBuilder.AlterColumn<int>(
                name: "ProductID",
                table: "Transaction_Details",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
