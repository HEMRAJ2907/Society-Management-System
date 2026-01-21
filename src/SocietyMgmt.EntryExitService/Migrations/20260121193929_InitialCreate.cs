using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SocietyMgmt.EntryExitService.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "entry_exit_logs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ResidentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SocietyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LogType = table.Column<int>(type: "int", nullable: false),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GateName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    VerificationMethod = table.Column<int>(type: "int", nullable: false),
                    Purpose = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    VehicleNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    AccompanyingPersons = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    VerifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PhotoUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_entry_exit_logs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_entry_exit_logs_ResidentId",
                table: "entry_exit_logs",
                column: "ResidentId");

            migrationBuilder.CreateIndex(
                name: "IX_entry_exit_logs_ResidentId_Timestamp",
                table: "entry_exit_logs",
                columns: new[] { "ResidentId", "Timestamp" });

            migrationBuilder.CreateIndex(
                name: "IX_entry_exit_logs_SocietyId",
                table: "entry_exit_logs",
                column: "SocietyId");

            migrationBuilder.CreateIndex(
                name: "IX_entry_exit_logs_SocietyId_Timestamp",
                table: "entry_exit_logs",
                columns: new[] { "SocietyId", "Timestamp" });

            migrationBuilder.CreateIndex(
                name: "IX_entry_exit_logs_Timestamp",
                table: "entry_exit_logs",
                column: "Timestamp");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "entry_exit_logs");
        }
    }
}
