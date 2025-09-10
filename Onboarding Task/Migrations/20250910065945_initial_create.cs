using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Onboarding_Task.Migrations
{
    /// <inheritdoc />
    public partial class initial_create : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ArFirst = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ArSecond = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ArMiddle = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ArLast = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EnFirst = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EnSecond = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EnMiddle = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EnLast = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CountryCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    BirthDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NationalId = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    JobNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    MaritalStatus = table.Column<int>(type: "int", nullable: false),
                    AddressAr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    AddressEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
