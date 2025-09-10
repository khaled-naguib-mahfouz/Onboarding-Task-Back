using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Onboarding_Task.Migrations
{
    /// <inheritdoc />
    public partial class country_codes_seeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CountryCodes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Label = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CountryCodes", x => x.Id);
                });
            migrationBuilder.InsertData(
    table: "CountryCodes",
    columns: new[] { "Id", "Value", "Label" },
    values: new object[,]
    {
        { 1, "SAU", "SAU 966" },
        { 2, "UAE", "UAE 971" }
    });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CountryCodes");
        }
    }
}
