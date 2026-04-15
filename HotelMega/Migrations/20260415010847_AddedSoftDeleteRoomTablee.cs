using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelMega.Migrations
{
    /// <inheritdoc />
    public partial class AddedSoftDeleteRoomTablee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Deleted",
                table: "Rooms",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Deleted",
                table: "Rooms");
        }
    }
}
