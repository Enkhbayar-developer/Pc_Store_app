using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace My_Graduation_Project_BuildYourPC_Rework.Migrations
{
    /// <inheritdoc />
    public partial class rowsaddtoorderdetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5b1fda8b-baed-4ce9-97c0-ff652be6a56c");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "b74286d5-eab7-407e-8f63-1bacacff6d42");

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "OrderDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Process",
                table: "OrderDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ShipAddress",
                table: "OrderDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ShipCommitee",
                table: "OrderDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ShipDistrict",
                table: "OrderDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "160926e0-b1d0-46e1-bbd4-44d089839d24", null, "Client", "Client" },
                    { "7c3e79ea-4c8d-4fc6-bd30-77f8db321bb5", null, "Administrator", "Administrator" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "160926e0-b1d0-46e1-bbd4-44d089839d24");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7c3e79ea-4c8d-4fc6-bd30-77f8db321bb5");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "OrderDetails");

            migrationBuilder.DropColumn(
                name: "Process",
                table: "OrderDetails");

            migrationBuilder.DropColumn(
                name: "ShipAddress",
                table: "OrderDetails");

            migrationBuilder.DropColumn(
                name: "ShipCommitee",
                table: "OrderDetails");

            migrationBuilder.DropColumn(
                name: "ShipDistrict",
                table: "OrderDetails");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "5b1fda8b-baed-4ce9-97c0-ff652be6a56c", null, "Client", "Client" },
                    { "b74286d5-eab7-407e-8f63-1bacacff6d42", null, "Administrator", "Administrator" }
                });
        }
    }
}
