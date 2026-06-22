using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FYPProject.Migrations
{
    /// <inheritdoc />
    public partial class CleanupExportRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GenerateVideo",
                table: "ExportRequest");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "GenerateVideo",
                table: "ExportRequest",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }
    }
}
