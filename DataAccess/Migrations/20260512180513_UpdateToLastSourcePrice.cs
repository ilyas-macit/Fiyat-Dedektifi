using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UpdateToLastSourcePrice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxSourcePrice",
                table: "Products");

            migrationBuilder.RenameColumn(
                name: "MinSourcePrice",
                table: "Products",
                newName: "LastSourcePrice");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LastSourcePrice",
                table: "Products",
                newName: "MinSourcePrice");

            migrationBuilder.AddColumn<decimal>(
                name: "MaxSourcePrice",
                table: "Products",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
