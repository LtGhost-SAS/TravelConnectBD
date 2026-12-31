using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TravelConnectBD.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddReactionsAndPhotoComments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ReactionType",
                table: "Likes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "Comments",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReactionType",
                table: "Likes");

            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "Comments");
        }
    }
}
