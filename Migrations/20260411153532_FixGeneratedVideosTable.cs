using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FYPProject.Migrations
{
    /// <inheritdoc />
    public partial class FixGeneratedVideosTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GeneratedVideo_AspNetUsers_ApplicationUserId",
                table: "GeneratedVideo");

            migrationBuilder.DropForeignKey(
                name: "FK_GeneratedVideo_Presentations_PresentationId",
                table: "GeneratedVideo");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GeneratedVideo",
                table: "GeneratedVideo");

            migrationBuilder.RenameTable(
                name: "GeneratedVideo",
                newName: "GeneratedVideos");

            migrationBuilder.RenameIndex(
                name: "IX_GeneratedVideo_PresentationId",
                table: "GeneratedVideos",
                newName: "IX_GeneratedVideos_PresentationId");

            migrationBuilder.RenameIndex(
                name: "IX_GeneratedVideo_ApplicationUserId",
                table: "GeneratedVideos",
                newName: "IX_GeneratedVideos_ApplicationUserId");

            migrationBuilder.AlterColumn<string>(
                name: "LocalPath",
                table: "GeneratedImages",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ImageUrl",
                table: "GeneratedImages",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<string>(
                name: "VideoUrl",
                table: "GeneratedVideos",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AlterColumn<double>(
                name: "Duration",
                table: "GeneratedVideos",
                type: "REAL",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "GeneratedVideos",
                type: "TEXT",
                nullable: false,
                defaultValueSql: "datetime('now')",
                oldClrType: typeof(DateTime),
                oldType: "TEXT");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GeneratedVideos",
                table: "GeneratedVideos",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GeneratedVideos_AspNetUsers_ApplicationUserId",
                table: "GeneratedVideos",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GeneratedVideos_Presentations_PresentationId",
                table: "GeneratedVideos",
                column: "PresentationId",
                principalTable: "Presentations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GeneratedVideos_AspNetUsers_ApplicationUserId",
                table: "GeneratedVideos");

            migrationBuilder.DropForeignKey(
                name: "FK_GeneratedVideos_Presentations_PresentationId",
                table: "GeneratedVideos");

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

            migrationBuilder.RenameIndex(
                name: "IX_GeneratedVideos_ApplicationUserId",
                table: "GeneratedVideo",
                newName: "IX_GeneratedVideo_ApplicationUserId");

            migrationBuilder.AlterColumn<string>(
                name: "LocalPath",
                table: "GeneratedImages",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ImageUrl",
                table: "GeneratedImages",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<string>(
                name: "VideoUrl",
                table: "GeneratedVideo",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<int>(
                name: "Duration",
                table: "GeneratedVideo",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "REAL");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "GeneratedVideo",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "TEXT",
                oldDefaultValueSql: "datetime('now')");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GeneratedVideo",
                table: "GeneratedVideo",
                column: "Id");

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
        }
    }
}
