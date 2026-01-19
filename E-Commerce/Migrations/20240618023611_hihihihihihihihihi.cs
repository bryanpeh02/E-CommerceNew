using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_Commerce.Migrations
{
    /// <inheritdoc />
    public partial class hihihihihihihihihi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Transaction_History",
                columns: table => new
                {
                    TransactionHistoryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Subtotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SST = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Grandtotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TransactionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transaction_History", x => x.TransactionHistoryID);
                    table.ForeignKey(
                        name: "FK_Transaction_History_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "Transaction_Details",
                columns: table => new
                {
                    TransactionDetailsID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransactionhistoryID = table.Column<int>(type: "int", nullable: false),
                    ProductID = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transaction_Details", x => x.TransactionDetailsID);
                    table.ForeignKey(
                        name: "FK_Transaction_Details_Transaction_History_TransactionhistoryID",
                        column: x => x.TransactionhistoryID,
                        principalTable: "Transaction_History",
                        principalColumn: "TransactionHistoryID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_Details_TransactionhistoryID",
                table: "Transaction_Details",
                column: "TransactionhistoryID");

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_History_CustomerId",
                table: "Transaction_History",
                column: "CustomerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Transaction_Details");

            migrationBuilder.DropTable(
                name: "Transaction_History");
        }
    }
}
