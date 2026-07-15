using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OrderManagementCoreAPI.Migrations
{
    /// <inheritdoc />
    public partial class MoveImageToOrderDetail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "OrderMasters");

            migrationBuilder.AddColumn<bool>(
                name: "IsDelivered",
                table: "OrderMasters",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "OrderDetail",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDelivered",
                table: "OrderMasters");

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "OrderDetail");

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "OrderMasters",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
