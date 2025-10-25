using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace My_Graduation_Project_BuildYourPC_Rework.Migrations
{
    /// <inheritdoc />
    public partial class rolemigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "8f960a8a-7950-40d2-925a-e65bc9263015", null, "Client", "Client" },
                    { "f5cc3fe7-57bd-49d8-8458-06c64b390917", null, "Administrator", "Administrator" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "8f960a8a-7950-40d2-925a-e65bc9263015");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "f5cc3fe7-57bd-49d8-8458-06c64b390917");
        }
    }
}
