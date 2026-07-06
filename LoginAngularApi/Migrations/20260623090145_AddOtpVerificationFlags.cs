using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LoginAngularApi.Migrations
{
    /// <inheritdoc />
    public partial class AddOtpVerificationFlags : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsVerified",
                table: "EmailOtps",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsVerified",
                table: "EmailOtps");
        }
    }
}
