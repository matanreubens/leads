using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Leads.Models;
using Microsoft.AspNetCore.Authorization;

namespace Leads.Pages
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly LeadsDbContext _context;

        public IndexModel(LeadsDbContext context)
        {
            _context = context;
        }

        public IList<Lead> RecentLeads { get; set; } = default!;
        public SelectList AgentList { get; set; }
        public SelectList StatusList { get; set; }

        public IActionResult OnGet()
        {
            var currentAgentId = User.FindFirst("AgentId")?.Value;
            if (currentAgentId == "1") // Super Admin
            {
                return RedirectToPage("/Agents/Index");
            }

            // הפניה לדף הלידים עם מזהה הסוכן בנתיב
            var agentId = int.Parse(currentAgentId ?? "0");
            return RedirectToPage("/Leads/Index", new { agentId });
        }

        public async Task<IActionResult> OnPostChangeStatusAsync(int id, string status)
        {
            var lead = await _context.Leads.FindAsync(id);
            if (lead == null)
            {
                return NotFound();
            }

            lead.Status = status;
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        public async Task<string> GetAgentName(int? agentId)
        {
            if (!agentId.HasValue) return "";
            
            var agent = await _context.Agents.FindAsync(agentId.Value);
            return agent?.FullName ?? "";
        }
    }
}
