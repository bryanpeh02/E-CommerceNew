using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_Commerce.Migrations
{
    /// <inheritdoc />
    public partial class mono : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.DropPrimaryKey(
                name: "PK_Sellers",
                table: "Sellers");

            migrationBuilder.RenameTable(
                name: "SellerProfile",
                newName: "sellerProfile");

            migrationBuilder.RenameTable(
                name: "Products",
                newName: "products");

            migrationBuilder.RenameTable(
                name: "customers",
                newName: "Customers");

            migrationBuilder.RenameTable(
                name: "CustomerProfile",
                newName: "customerProfile");

            migrationBuilder.RenameTable(
                name: "Cart",
                newName: "cart");

            migrationBuilder.RenameTable(
                name: "Sellers",
                newName: "seller");

            migrationBuilder.RenameIndex(
                name: "IX_Products_SellersId",
                table: "products",
                newName: "IX_products_SellersId");

            migrationBuilder.RenameIndex(
                name: "IX_customers_CustomerProfileId",
                table: "Customers",
                newName: "IX_Customers_CustomerProfileId");

            migrationBuilder.RenameIndex(
                name: "IX_Cart_ProductsID",
                table: "cart",
                newName: "IX_cart_ProductsID");

            migrationBuilder.RenameIndex(
                name: "IX_Cart_CustomersId",
                table: "cart",
                newName: "IX_cart_CustomersId");

            migrationBuilder.RenameIndex(
                name: "IX_Sellers_SellerProfileID",
                table: "seller",
                newName: "IX_seller_SellerProfileID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_sellerProfile",
                table: "sellerProfile",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_products",
                table: "products",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Customers",
                table: "Customers",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_customerProfile",
                table: "customerProfile",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_cart",
                table: "cart",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_seller",
                table: "seller",
                column: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_cart_Customers_CustomersId",
                table: "cart",
                column: "CustomersId",
                principalTable: "Customers",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_cart_products_ProductsID",
                table: "cart",
                column: "ProductsID",
                principalTable: "products",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_customerProfile_CustomerProfileId",
                table: "Customers",
                column: "CustomerProfileId",
                principalTable: "customerProfile",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_products_seller_SellersId",
                table: "products",
                column: "SellersId",
                principalTable: "seller",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_seller_sellerProfile_SellerProfileID",
                table: "seller",
                column: "SellerProfileID",
                principalTable: "sellerProfile",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_cart_Customers_CustomersId",
                table: "cart");

            migrationBuilder.DropForeignKey(
                name: "FK_cart_products_ProductsID",
                table: "cart");

            migrationBuilder.DropForeignKey(
                name: "FK_Customers_customerProfile_CustomerProfileId",
                table: "Customers");

            migrationBuilder.DropForeignKey(
                name: "FK_products_seller_SellersId",
                table: "products");

            migrationBuilder.DropForeignKey(
                name: "FK_seller_sellerProfile_SellerProfileID",
                table: "seller");

            migrationBuilder.DropPrimaryKey(
                name: "PK_sellerProfile",
                table: "sellerProfile");

            migrationBuilder.DropPrimaryKey(
                name: "PK_products",
                table: "products");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Customers",
                table: "Customers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_customerProfile",
                table: "customerProfile");

            migrationBuilder.DropPrimaryKey(
                name: "PK_cart",
                table: "cart");

            migrationBuilder.DropPrimaryKey(
                name: "PK_seller",
                table: "seller");

            migrationBuilder.RenameTable(
                name: "sellerProfile",
                newName: "SellerProfile");

            migrationBuilder.RenameTable(
                name: "products",
                newName: "Products");

            migrationBuilder.RenameTable(
                name: "Customers",
                newName: "customers");

            migrationBuilder.RenameTable(
                name: "customerProfile",
                newName: "CustomerProfile");

            migrationBuilder.RenameTable(
                name: "cart",
                newName: "Cart");

            migrationBuilder.RenameTable(
                name: "seller",
                newName: "Sellers");

            migrationBuilder.RenameIndex(
                name: "IX_products_SellersId",
                table: "Products",
                newName: "IX_Products_SellersId");

            migrationBuilder.RenameIndex(
                name: "IX_Customers_CustomerProfileId",
                table: "customers",
                newName: "IX_customers_CustomerProfileId");

            migrationBuilder.RenameIndex(
                name: "IX_cart_ProductsID",
                table: "Cart",
                newName: "IX_Cart_ProductsID");

            migrationBuilder.RenameIndex(
                name: "IX_cart_CustomersId",
                table: "Cart",
                newName: "IX_Cart_CustomersId");

            migrationBuilder.RenameIndex(
                name: "IX_seller_SellerProfileID",
                table: "Sellers",
                newName: "IX_Sellers_SellerProfileID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SellerProfile",
                table: "SellerProfile",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Products",
                table: "Products",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_customers",
                table: "customers",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CustomerProfile",
                table: "CustomerProfile",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Cart",
                table: "Cart",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Sellers",
                table: "Sellers",
                column: "ID");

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
    }
}
