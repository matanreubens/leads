using Microsoft.EntityFrameworkCore.Migrations;

namespace Leads.Migrations
{
    public partial class UpdateExistingAgentsWithPublicId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // עדכון כל הרשומות הקיימות עם GUID חדש
            migrationBuilder.Sql(@"
                UPDATE Agents 
                SET PublicId = CONVERT(nvarchar(36), NEWID()) 
                WHERE PublicId IS NULL OR PublicId = ''");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // לא ניתן לשחזר את המזהים הקודמים
        }
    }
} 