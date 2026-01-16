using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Leads.Models;
using Microsoft.AspNetCore.Authorization;
using System;
using BCrypt.Net;

namespace Leads.Pages.Agents
{
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class EditModel : PageModel
    {
        private readonly LeadsDbContext _context;

        public EditModel(LeadsDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Agent Agent { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                Agent = new Agent();
                return Page();
            }

            var agent = await _context.Agents.FirstOrDefaultAsync(m => m.Id == id);
            if (agent == null)
            {
                return NotFound();
            }
            Agent = agent;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // וידוא שאחוז העמלה תקין
            if (Agent.CommissionPercentage < 0 || Agent.CommissionPercentage > 100)
            {
                ModelState.AddModelError("Agent.CommissionPercentage", "אחוז העמלה חייב להיות בין 0 ל-100");
                return Page();
            }

            if (Agent.Id == 0)
            {
                // Generate PublicId for new agent
                Agent.PublicId = Guid.NewGuid().ToString();
                
                // Hash the password for new agent
                Agent.Password = BCrypt.Net.BCrypt.HashPassword(Agent.Password);
                Agent.IsActive = true;
                _context.Agents.Add(Agent);
            }
            else
            {
                var existingAgent = await _context.Agents.FindAsync(Agent.Id);
                if (existingAgent == null)
                {
                    return NotFound();
                }

                // עדכון רק השדות שאנחנו רוצים לאפשר לעדכן
                existingAgent.FullName = Agent.FullName;
                existingAgent.Email = Agent.Email;
                existingAgent.Phone = Agent.Phone;
                existingAgent.CommissionPercentage = Agent.CommissionPercentage;
                existingAgent.IsAdmin = Agent.IsAdmin;

                _context.Attach(existingAgent).State = EntityState.Modified;
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AgentExists(Agent.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool AgentExists(int id)
        {
            return _context.Agents.Any(e => e.Id == id);
        }
    }
} 