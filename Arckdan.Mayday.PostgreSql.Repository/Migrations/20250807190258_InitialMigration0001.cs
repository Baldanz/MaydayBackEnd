using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arckdan.Mayday.PostgreSql.Repository.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration0001 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LeadsApplication",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LeadApplicationName = table.Column<string>(type: "text", nullable: false),
                    LeadApplicationSurname = table.Column<string>(type: "text", nullable: false),
                    LeadApplicationWhatsApp = table.Column<long>(type: "bigint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeadsApplication", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LeadsApplication");
        }
    }
}
