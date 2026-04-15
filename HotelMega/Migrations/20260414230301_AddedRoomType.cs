using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelMega.Migrations
{
    /// <inheritdoc />
    public partial class AddedRoomType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsUnavailable",
                table: "Rooms",
                newName: "IsBooked");

            migrationBuilder.AddColumn<int>(
                name: "RoomType",
                table: "Rooms",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RoomType",
                table: "Rooms");

            migrationBuilder.RenameColumn(
                name: "IsBooked",
                table: "Rooms",
                newName: "IsUnavailable");
        }
    }
}
