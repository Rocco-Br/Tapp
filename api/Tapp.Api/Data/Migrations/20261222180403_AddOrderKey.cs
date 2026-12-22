using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tapp.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Orders_PlacedById",
                table: "Orders");

            migrationBuilder.AddColumn<Guid>(
                name: "Key",
                table: "Orders",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_PlacedById_Key",
                table: "Orders",
                columns: new[] { "PlacedById", "Key" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Orders_PlacedById_Key",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Key",
                table: "Orders");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_PlacedById",
                table: "Orders",
                column: "PlacedById");
        }
    }
}
