using Microsoft.EntityFrameworkCore;
using Leads.Models;
using BCrypt.Net;
using Microsoft.Extensions.DependencyInjection;

namespace Leads.Data
{
    public static class ResetAdminUser
    {
        public static async Task ResetAdmin(LeadsDbContext context)
        {
            // בדיקה אם יש כבר מנהל ראשי
            var mainAdmin = await context.Agents.FirstOrDefaultAsync(a => a.Id == 1);
            if (mainAdmin == null)
            {
                // יצירת מנהל ראשי חדש
                mainAdmin = new Agent
                {
                    Id = 1,
                    FullName = "מנהל ראשי",
                    Email = "admin@leads.com",
                    Phone = "0500000000",
                    Password = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                    IsAdmin = true,
                    PublicId = Guid.NewGuid().ToString()
                };
                context.Agents.Add(mainAdmin);
                await context.SaveChangesAsync();
            }
        }
    }
} 