using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComplianceNavigator.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddActionNameToTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ActionName",
                table: "BusinessActions",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActionName",
                table: "BusinessActions");
        }
    }
}
