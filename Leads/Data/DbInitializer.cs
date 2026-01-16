using Leads.Models;

namespace Leads.Data
{
    public static class DbInitializer
    {
        public static void Initialize(LeadsDbContext context)
        {
            context.Database.EnsureCreated();

            // Look for any agents
            if (context.Agents.Any())
            {
                return;   // DB has been seeded
            }

            // יצירת מנהל ראשי
            var mainAdmin = new Agent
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
            context.SaveChanges();

            // יצירת סוכן דוגמה
            var demoAgent = new Agent
            {
                FullName = "סוכן דוגמה",
                Email = "demo@leads.com",
                Phone = "0500000000",
                Password = BCrypt.Net.BCrypt.HashPassword("Demo123!"),
                IsAdmin = false,
                PublicId = Guid.NewGuid().ToString()
            };
            context.Agents.Add(demoAgent);
            context.SaveChanges();

            // קישור הסוכן למנהל הראשי
            var agentToAdmin = new AgentToAdmin
            {
                AdminId = mainAdmin.Id,
                AgentId = demoAgent.Id
            };
            context.AgentToAdmins.Add(agentToAdmin);
            context.SaveChanges();

            // יצירת ליד דוגמה
            var demoLead = new Lead
            {
                FirstName = "ישראל",
                LastName = "ישראלי",
                Phone = "0501234567",
                IdNumber = "123456789",
                InsuranceType = "ביטוח חיים",
                Status = "ליד חדש",
                Notes = "ליד לדוגמה",
                AgentId = demoAgent.Id
            };
            context.Leads.Add(demoLead);
            context.SaveChanges();
        }
    }
} 