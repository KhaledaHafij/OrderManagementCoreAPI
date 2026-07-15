using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OrderManagementCoreAPI.Migrations
{
    /// <inheritdoc />
    public partial class MoveImageUrlToMaster : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "OrderDetail");

            migrationBuilder.AlterColumn<string>(
                name: "CustomerName",
                table: "OrderMasters",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "OrderMasters",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "OrderMasters");

            migrationBuilder.AlterColumn<string>(
                name: "CustomerName",
                table: "OrderMasters",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "OrderDetail",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
