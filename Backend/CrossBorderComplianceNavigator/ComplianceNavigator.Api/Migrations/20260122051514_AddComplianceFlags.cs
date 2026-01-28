using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComplianceNavigator.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddComplianceFlags : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsChecked",
                table: "BusinessActions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsCompliant",
                table: "BusinessActions",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsChecked",
                table: "BusinessActions");

            migrationBuilder.DropColumn(
                name: "IsCompliant",
                table: "BusinessActions");
        }
    }
}
