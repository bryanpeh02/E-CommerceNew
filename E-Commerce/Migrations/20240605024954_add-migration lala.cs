using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_Commerce.Migrations
{
    /// <inheritdoc />
    public partial class addmigrationlala : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Carts_customer_CustomersId",
                table: "Carts");

            migrationBuilder.DropForeignKey(
                name: "FK_Carts_product_ProductsID",
                table: "Carts");

            migrationBuilder.DropForeignKey(
                name: "FK_customer_CustomerProfiles_CustomerProfileId",
                table: "customer");

            migrationBuilder.DropForeignKey(
                name: "FK_product_Seller_SellersId",
                table: "product");

            migrationBuilder.DropForeignKey(
                name: "FK_Seller_SellerProfiles_SellerProfileID",
                table: "Seller");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SellerProfiles",
                table: "SellerProfiles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Seller",
                table: "Seller");

            migrationBuilder.DropPrimaryKey(
                name: "PK_product",
                table: "product");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CustomerProfiles",
                table: "CustomerProfiles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_customer",
                table: "customer");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Carts",
                table: "Carts");

            migrationBuilder.RenameTable(
                name: "SellerProfiles",
                newName: "SellerProfile");

            migrationBuilder.RenameTable(
                name: "Seller",
                newName: "Sellers");

            migrationBuilder.RenameTable(
                name: "product",
                newName: "Products");

            migrationBuilder.RenameTable(
                name: "CustomerProfiles",
                newName: "CustomerProfile");

            migrationBuilder.RenameTable(
                name: "customer",
                newName: "customers");

            migrationBuilder.RenameTable(
                name: "Carts",
                newName: "Cart");

            migrationBuilder.RenameIndex(
                name: "IX_Seller_SellerProfileID",
                table: "Sellers",
                newName: "IX_Sellers_SellerProfileID");

            migrationBuilder.RenameIndex(
                name: "IX_product_SellersId",
                table: "Products",
                newName: "IX_Products_SellersId");

            migrationBuilder.RenameIndex(
                name: "IX_customer_CustomerProfileId",
                table: "customers",
                newName: "IX_customers_CustomerProfileId");

            migrationBuilder.RenameIndex(
                name: "IX_Carts_ProductsID",
                table: "Cart",
                newName: "IX_Cart_ProductsID");

            migrationBuilder.RenameIndex(
                name: "IX_Carts_CustomersId",
                table: "Cart",
                newName: "IX_Cart_CustomersId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SellerProfile",
                table: "SellerProfile",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Sellers",
                table: "Sellers",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Products",
                table: "Products",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CustomerProfile",
                table: "CustomerProfile",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_customers",
                table: "customers",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Cart",
                table: "Cart",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Cart_Products_ProductsID",
                table: "Cart",
                column: "ProductsID",
                principalTable: "Products",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Cart_customers_CustomersId",
                table: "Cart",
                column: "CustomersId",
                principalTable: "customers",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_customers_CustomerProfile_CustomerProfileId",
                table: "customers",
                column: "CustomerProfileId",
                principalTable: "CustomerProfile",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Sellers_SellersId",
                table: "Products",
                column: "SellersId",
                principalTable: "Sellers",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Sellers_SellerProfile_SellerProfileID",
                table: "Sellers",
                column: "SellerProfileID",
                principalTable: "SellerProfile",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cart_Products_ProductsID",
                table: "Cart");

            migrationBuilder.DropForeignKey(
                name: "FK_Cart_customers_CustomersId",
                table: "Cart");

            migrationBuilder.DropForeignKey(
                name: "FK_customers_CustomerProfile_CustomerProfileId",
                table: "customers");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Sellers_SellersId",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Sellers_SellerProfile_SellerProfileID",
                table: "Sellers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Sellers",
                table: "Sellers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SellerProfile",
                table: "SellerProfile");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Products",
                table: "Products");

            migrationBuilder.DropPrimaryKey(
                name: "PK_customers",
                table: "customers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CustomerProfile",
                table: "CustomerProfile");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Cart",
                table: "Cart");

            migrationBuilder.RenameTable(
                name: "Sellers",
                newName: "Seller");

            migrationBuilder.RenameTable(
                name: "SellerProfile",
                newName: "SellerProfiles");

            migrationBuilder.RenameTable(
                name: "Products",
                newName: "product");

            migrationBuilder.RenameTable(
                name: "customers",
                newName: "customer");

            migrationBuilder.RenameTable(
                name: "CustomerProfile",
                newName: "CustomerProfiles");

            migrationBuilder.RenameTable(
                name: "Cart",
                newName: "Carts");

            migrationBuilder.RenameIndex(
                name: "IX_Sellers_SellerProfileID",
                table: "Seller",
                newName: "IX_Seller_SellerProfileID");

            migrationBuilder.RenameIndex(
                name: "IX_Products_SellersId",
                table: "product",
                newName: "IX_product_SellersId");

            migrationBuilder.RenameIndex(
                name: "IX_customers_CustomerProfileId",
                table: "customer",
                newName: "IX_customer_CustomerProfileId");

            migrationBuilder.RenameIndex(
                name: "IX_Cart_ProductsID",
                table: "Carts",
                newName: "IX_Carts_ProductsID");

            migrationBuilder.RenameIndex(
                name: "IX_Cart_CustomersId",
                table: "Carts",
                newName: "IX_Carts_CustomersId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Seller",
                table: "Seller",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SellerProfiles",
                table: "SellerProfiles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_product",
                table: "product",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_customer",
                table: "customer",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CustomerProfiles",
                table: "CustomerProfiles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Carts",
                table: "Carts",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Carts_customer_CustomersId",
                table: "Carts",
                column: "CustomersId",
                principalTable: "customer",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Carts_product_ProductsID",
                table: "Carts",
                column: "ProductsID",
                principalTable: "product",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_customer_CustomerProfiles_CustomerProfileId",
                table: "customer",
                column: "CustomerProfileId",
                principalTable: "CustomerProfiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_product_Seller_SellersId",
                table: "product",
                column: "SellersId",
                principalTable: "Seller",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Seller_SellerProfiles_SellerProfileID",
                table: "Seller",
                column: "SellerProfileID",
                principalTable: "SellerProfiles",
                principalColumn: "Id");
        }
    }
}
