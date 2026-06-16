using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Graduation.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddJournalEntryUniqueIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MaintenanceJournalEntries_NomenclatureId",
                table: "MaintenanceJournalEntries");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceJournalEntries_NomenclatureId_EntryNumber",
                table: "MaintenanceJournalEntries",
                columns: new[] { "NomenclatureId", "EntryNumber" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MaintenanceJournalEntries_NomenclatureId_EntryNumber",
                table: "MaintenanceJournalEntries");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceJournalEntries_NomenclatureId",
                table: "MaintenanceJournalEntries",
                column: "NomenclatureId");
        }
    }
}
