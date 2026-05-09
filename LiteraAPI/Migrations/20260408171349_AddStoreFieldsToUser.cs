using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LiteraAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddStoreFieldsToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DoubleChanceJokerCount",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "FiftyFiftyJokerCount",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Points",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0);

          /*  migrationBuilder.AddColumn<int>(
                name: "ReportCount",
                table: "Comments",
                type: "int",
                nullable: false,
                defaultValue: 0);*/
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DoubleChanceJokerCount",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "FiftyFiftyJokerCount",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Points",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "ReportCount",
                table: "Comments");
        }
    }
}
