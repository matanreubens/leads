using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Leads.Models;
using Microsoft.AspNetCore.Authorization;

namespace Leads.Pages.Leads
{
    [Authorize]
    public class DetailsModel : PageModel
    {
        private readonly LeadsDbContext _context;

        public DetailsModel(LeadsDbContext context)
        {
            _context = context;
        }

        public Lead Lead { get; set; } = default!;
        public string AgentName { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lead = await _context.Leads
                .Include(l => l.LeadComments)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (lead == null)
            {
                return NotFound();
            }

            // בדיקת הרשאות
            var currentAgentId = int.Parse(User.FindFirst("AgentId")?.Value ?? "0");
            var isAdmin = User.IsInRole("Admin") || User.IsInRole("SuperAdmin");
            
            bool hasAccess;
            if (isAdmin)
            {
                // מנהל יכול לראות את כל הלידים שהוא מנהל
                hasAccess = await _context.LeadToAdmins
                    .AnyAsync(lta => lta.AdminId == currentAgentId && lta.LeadId == id);
            }
            else
            {
                // סוכן רגיל יכול לראות רק את הלידים שלו
                hasAccess = lead.AgentId == currentAgentId;
            }

            if (!hasAccess)
            {
                return Forbid();
            }

            // קבלת שם הסוכן
            if (lead.AgentId.HasValue)
            {
                var agent = await _context.Agents.FirstOrDefaultAsync(a => a.Id == lead.AgentId);
                AgentName = agent?.FullName ?? "לא ידוע";
            }

            Lead = lead;
            return Page();
        }
    }
} 