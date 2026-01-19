using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_Commerce.Migrations
{
    /// <inheritdoc />
    public partial class jijijojo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Active",
                table: "seller");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "seller",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "seller");

            migrationBuilder.AddColumn<bool>(
                name: "Active",
                table: "seller",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
