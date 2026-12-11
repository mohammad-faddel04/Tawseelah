using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tawseelah.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Phase3PaymentAndRiderConcurrency : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Payments_RideId",
                table: "Payments");

            migrationBuilder.AddColumn<int>(
                name: "Version",
                table: "Riders",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Payments_RideId",
                table: "Payments",
                column: "RideId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Payments_RideId",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "Version",
                table: "Riders");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_RideId",
                table: "Payments",
                column: "RideId");
        }
    }
}
