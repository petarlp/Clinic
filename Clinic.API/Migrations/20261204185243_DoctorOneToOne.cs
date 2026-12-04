using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Clinic.API.Migrations
{
    /// <inheritdoc />
    public partial class DoctorOneToOne : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Doctors_OwnerId",
                table: "Doctors");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_OwnerId",
                table: "Doctors",
                column: "OwnerId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Doctors_OwnerId",
                table: "Doctors");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_OwnerId",
                table: "Doctors",
                column: "OwnerId");
        }
    }
}
