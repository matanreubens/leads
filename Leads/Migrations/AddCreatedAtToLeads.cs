using Microsoft.EntityFrameworkCore.Migrations;

namespace Leads.Migrations
{
    public partial class AddCreatedAtToLeads : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Leads",
                type: "datetime",
                nullable: false,
                defaultValueSql: "GETDATE()");

            // עדכון הרשומות הקיימות
            migrationBuilder.Sql("UPDATE Leads SET CreatedAt = GETDATE() WHERE CreatedAt IS NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Leads");
        }
    }
} 