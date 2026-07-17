using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlantTracker.Migrations
{
    /// <inheritdoc />
    public partial class AddedEarnedToday : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<float>(
                name: "EarnedToday",
                table: "Projects",
                type: "float",
                nullable: false,
                defaultValue: 0f);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EarnedToday",
                table: "Projects");
        }
    }
}
