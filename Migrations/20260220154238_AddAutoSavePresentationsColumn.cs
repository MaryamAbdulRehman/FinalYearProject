using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FYPProject.Migrations
{
    /// <inheritdoc />
    public partial class AddAutoSavePresentationsColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Presentations_CreatedAt",
                table: "Presentations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GeneratedVideos",
                table: "GeneratedVideos");

            migrationBuilder.RenameTable(
                name: "GeneratedVideos",
                newName: "GeneratedVideo");

            migrationBuilder.RenameIndex(
                name: "IX_GeneratedVideos_PresentationId",
                table: "GeneratedVideo",
                newName: "IX_GeneratedVideo_PresentationId");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Presentations",
                type: "TEXT",
                maxLength: 50,
                nullable: true,
                defaultValue: "draft",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Presentations",
                type: "TEXT",
                nullable: false,
                defaultValueSql: "datetime('now')",
                oldClrType: typeof(DateTime),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<string>(
                name: "Content",
                table: "Presentations",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserEmail",
                table: "Presentations",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "PresentationId",
                table: "GeneratedImages",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<string>(
                name: "ImageUrl",
                table: "GeneratedImages",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "GeneratedImages",
                type: "TEXT",
                nullable: false,
                defaultValueSql: "datetime('now')",
                oldClrType: typeof(DateTime),
                oldType: "TEXT");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "GeneratedImages",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AspectRatio",
                table: "GeneratedImages",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ErrorMessage",
                table: "GeneratedImages",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Height",
                table: "GeneratedImages",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "LocalPath",
                table: "GeneratedImages",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "GeneratedImages",
                type: "TEXT",
                nullable: false,
                defaultValue: "completed");

            migrationBuilder.AddColumn<string>(
                name: "UserEmail",
                table: "GeneratedImages",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "GeneratedImages",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Width",
                table: "GeneratedImages",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "AutoSavePresentations",
                table: "AspNetUsers",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "DefaultImageStyle",
                table: "AspNetUsers",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DefaultTemplate",
                table: "AspNetUsers",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "GeneratedVideo",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_GeneratedVideo",
                table: "GeneratedVideo",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "ExportRequest",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", nullable: false),
                    Topic = table.Column<string>(type: "TEXT", nullable: false),
                    SlideCount = table.Column<int>(type: "INTEGER", nullable: false),
                    GenerateImages = table.Column<bool>(type: "INTEGER", nullable: false),
                    GenerateVideo = table.Column<bool>(type: "INTEGER", nullable: false),
                    SlidesJson = table.Column<string>(type: "TEXT", nullable: false),
                    FilePath = table.Column<string>(type: "TEXT", nullable: true),
                    ExportFormat = table.Column<string>(type: "TEXT", nullable: true),
                    Status = table.Column<string>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ProcessedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    UserId = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExportRequest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExportRequest_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_GeneratedImages_ApplicationUserId",
                table: "GeneratedImages",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_GeneratedVideo_ApplicationUserId",
                table: "GeneratedVideo",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ExportRequest_UserId",
                table: "ExportRequest",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_GeneratedImages_AspNetUsers_ApplicationUserId",
                table: "GeneratedImages",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GeneratedImages_Presentations_PresentationId",
                table: "GeneratedImages",
                column: "PresentationId",
                principalTable: "Presentations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_GeneratedVideo_AspNetUsers_ApplicationUserId",
                table: "GeneratedVideo",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GeneratedVideo_Presentations_PresentationId",
                table: "GeneratedVideo",
                column: "PresentationId",
                principalTable: "Presentations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Presentations_AspNetUsers_UserId",
                table: "Presentations",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GeneratedImages_AspNetUsers_ApplicationUserId",
                table: "GeneratedImages");

            migrationBuilder.DropForeignKey(
                name: "FK_GeneratedImages_Presentations_PresentationId",
                table: "GeneratedImages");

            migrationBuilder.DropForeignKey(
                name: "FK_GeneratedVideo_AspNetUsers_ApplicationUserId",
                table: "GeneratedVideo");

            migrationBuilder.DropForeignKey(
                name: "FK_GeneratedVideo_Presentations_PresentationId",
                table: "GeneratedVideo");

            migrationBuilder.DropForeignKey(
                name: "FK_Presentations_AspNetUsers_UserId",
                table: "Presentations");

            migrationBuilder.DropTable(
                name: "ExportRequest");

            migrationBuilder.DropIndex(
                name: "IX_GeneratedImages_ApplicationUserId",
                table: "GeneratedImages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GeneratedVideo",
                table: "GeneratedVideo");

            migrationBuilder.DropIndex(
                name: "IX_GeneratedVideo_ApplicationUserId",
                table: "GeneratedVideo");

            migrationBuilder.DropColumn(
                name: "UserEmail",
                table: "Presentations");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "GeneratedImages");

            migrationBuilder.DropColumn(
                name: "AspectRatio",
                table: "GeneratedImages");

            migrationBuilder.DropColumn(
                name: "ErrorMessage",
                table: "GeneratedImages");

            migrationBuilder.DropColumn(
                name: "Height",
                table: "GeneratedImages");

            migrationBuilder.DropColumn(
                name: "LocalPath",
                table: "GeneratedImages");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "GeneratedImages");

            migrationBuilder.DropColumn(
                name: "UserEmail",
                table: "GeneratedImages");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "GeneratedImages");

            migrationBuilder.DropColumn(
                name: "Width",
                table: "GeneratedImages");

            migrationBuilder.DropColumn(
                name: "AutoSavePresentations",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "DefaultImageStyle",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "DefaultTemplate",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "GeneratedVideo");

            migrationBuilder.RenameTable(
                name: "GeneratedVideo",
                newName: "GeneratedVideos");

            migrationBuilder.RenameIndex(
                name: "IX_GeneratedVideo_PresentationId",
                table: "GeneratedVideos",
                newName: "IX_GeneratedVideos_PresentationId");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Presentations",
                type: "TEXT",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 50,
                oldNullable: true,
                oldDefaultValue: "draft");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Presentations",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "TEXT",
                oldDefaultValueSql: "datetime('now')");

            migrationBuilder.AlterColumn<string>(
                name: "Content",
                table: "Presentations",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<int>(
                name: "PresentationId",
                table: "GeneratedImages",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ImageUrl",
                table: "GeneratedImages",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "GeneratedImages",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "TEXT",
                oldDefaultValueSql: "datetime('now')");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GeneratedVideos",
                table: "GeneratedVideos",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Presentations_CreatedAt",
                table: "Presentations",
                column: "CreatedAt");
        }
    }
}
