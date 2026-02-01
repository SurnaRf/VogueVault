using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Common.Migrations
{
    /// <inheritdoc />
    public partial class FixAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "FirstName", "LastName", "PasswordHash", "Username" },
                values: new object[] { 1, "admin@example.com", "Admini", "Strator", "AQAAAAEAACcQAAAAENdJlfR79pw3U9aFHR18ve3QFPkA5neKQBGiX1Y3sgp1aTuZlIRZjq6lne9HlV9NUQ==", "admin" });
        }
    }
}
