using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Clinic.API.Migrations
{
    /// <inheritdoc />
    public partial class AddAmbulatoryLists : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AmbulatoryLists",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    MkbId = table.Column<int>(type: "int", nullable: false),
                    MainDiagnose = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    MedHistory = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    ObjState = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    MedResearch = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    Teraphy = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    OwnerId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AmbulatoryLists", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AmbulatoryLists_AspNetUsers_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AmbulatoryLists_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AmbulatoryLists_Mkbs_MkbId",
                        column: x => x.MkbId,
                        principalTable: "Mkbs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AmbulatoryLists_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AmbulatoryLists_DoctorId",
                table: "AmbulatoryLists",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_AmbulatoryLists_MkbId",
                table: "AmbulatoryLists",
                column: "MkbId");

            migrationBuilder.CreateIndex(
                name: "IX_AmbulatoryLists_OwnerId",
                table: "AmbulatoryLists",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_AmbulatoryLists_PatientId",
                table: "AmbulatoryLists",
                column: "PatientId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AmbulatoryLists");
        }
    }
}
