using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Postify_Api.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedEmailVerification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "EmailVerifications",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "CodeHash",
                table: "EmailVerifications",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "EmailVerifications",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_EmailVerifications_CreatedAt",
                table: "EmailVerifications",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_EmailVerifications_Email_IsUsed_ExpiresAt",
                table: "EmailVerifications",
                columns: new[] { "Email", "IsUsed", "ExpiresAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_EmailVerifications_CreatedAt",
                table: "EmailVerifications");

            migrationBuilder.DropIndex(
                name: "IX_EmailVerifications_Email_IsUsed_ExpiresAt",
                table: "EmailVerifications");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "EmailVerifications");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "EmailVerifications",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256);

            migrationBuilder.AlterColumn<string>(
                name: "CodeHash",
                table: "EmailVerifications",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);
        }
    }
}
