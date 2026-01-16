using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Leads.Models;
using Microsoft.AspNetCore.Authorization;
using System.Net.Mail;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Leads.Pages.Leads
{
    [Authorize(Roles = "Admin")]
    public class EditModel : PageModel
    {
        private readonly LeadsDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<EditModel> _logger;
        private readonly IWebHostEnvironment _environment;

        public EditModel(LeadsDbContext context, IConfiguration configuration, ILogger<EditModel> logger, IWebHostEnvironment environment)
        {
            _context = context;
            _configuration = configuration;
            _logger = logger;
            _environment = environment;
        }

        [BindProperty]
        public Lead Lead { get; set; } = default!;
        public SelectList InsuranceTypes { get; set; }
        public SelectList StatusList { get; set; }
        public string AgentName { get; set; }
        public decimal AgentCommissionPercentage { get; set; }
        public decimal? CalculatedCommission { get; set; }

        [BindProperty]
        public IFormFile? NewDocumentFile { get; set; }

        public List<LeadComment> Comments { get; set; } = new List<LeadComment>();

        public string GetStatusColor(string status) => status switch
        {
            "לא מעוניין" => "bg-danger text-white",
            "נסגר" => "bg-success text-white",
            "בטיפול" => "bg-warning",
            "המתנה לחזרה" => "bg-info text-white",
            "בקשה פגישה" => "bg-primary text-white",
            "נקבעה פגישה" => "bg-success text-white",
            "לחזור בהמשך" => "bg-secondary text-white",
            "מספר שגוי" => "bg-dark text-white",
            "מחכה למידע" => "bg-warning",
            "לא רלוונטי" => "bg-danger text-white",
            "לא חוקי" => "bg-dark text-white",
            _ => ""
        };

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lead = await _context.Leads.FirstOrDefaultAsync(m => m.Id == id);
            if (lead == null)
            {
                return NotFound();
            }

            // בדיקת הרשאות
            var currentAgentId = int.Parse(User.FindFirst("AgentId")?.Value ?? "0");
            var hasAccess = await _context.LeadToAdmins
                .AnyAsync(lta => lta.AdminId == currentAgentId && lta.LeadId == id);

            if (!hasAccess)
            {
                return Forbid();
            }

            Lead = lead;

            // קבלת שם הסוכן ואחוז העמלה שלו
            var agent = await _context.Agents.FindAsync(lead.AgentId);
            AgentName = agent?.FullName ?? "";
            AgentCommissionPercentage = agent?.CommissionPercentage ?? 0;
            
            // חישוב העמלה
            if (Lead.DealAmount.HasValue)
            {
                CalculatedCommission = Lead.DealAmount * (AgentCommissionPercentage / 100);
                Lead.CommissionAmount = CalculatedCommission;
            }

            InsuranceTypes = new SelectList(new[] { 
                "ביטוח חיים", "ביטוח בריאות", "ביטוח רכב", "ביטוח דירה", 
                "ביטוח עסק", "ביטוח משכנתא", "ביטוח תאונות אישיות", "אחר" 
            });

            StatusList = new SelectList(new[] { 
                "לא מעוניין",
                "נסגר",
                "בטיפול",
                "המתנה לחזרה",
                "בקשה פגישה",
                "נקבעה פגישה",
                "לחזור בהמשך",
                "מספר שגוי",
                "מחכה למידע",
                "לא רלוונטי",
                "לא חוקי"
            });

            Comments = await _context.LeadComments
                .Where(c => c.LeadId == id)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // טיפול בשדות הצ'קבוקס
            Lead.HasInsuranceHistory = Request.Form["Lead.HasInsuranceHistory"].ToString() == "true";
            Lead.HasJewelry = Request.Form["Lead.HasJewelry"].ToString() == "true";

            // חישוב העמלה מחדש
            var agent = await _context.Agents.FindAsync(Lead.AgentId);
            if (agent != null && Lead.DealAmount.HasValue)
            {
                Lead.CommissionAmount = Lead.DealAmount * (agent.CommissionPercentage / 100);
            }

            _context.Attach(Lead).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LeadExists(Lead.Id))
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

        private bool LeadExists(int id)
        {
            return _context.Leads.Any(e => e.Id == id);
        }

       
        public async Task<IActionResult> OnPostAddCommentAsync([FromRoute] int id, [FromForm] string comment)
        {
            if (string.IsNullOrWhiteSpace(comment) || id == 0)
            {
                return BadRequest("ההערה לא יכולה להיות ריקה");
            }

            // בדיקת הרשאות
            var currentAgentId = int.Parse(User.FindFirst("AgentId")?.Value ?? "0");
            var hasAccess = await _context.LeadToAdmins
                .AnyAsync(lta => lta.AdminId == currentAgentId && lta.LeadId == id);

            if (!hasAccess)
            {
                return Forbid();
            }

            var userId = int.Parse(User.FindFirst("AgentId")?.Value ?? "0");
            // קבלת שם המשתמש מהמסד נתונים
            var agent = await _context.Agents.FindAsync(userId);
            var userName = agent?.FullName ?? "משתמש לא ידוע";

            var newComment = new LeadComment
            {
                LeadId = id,
                Comment = comment,
                CreatedAt = DateTime.Now,
                CreatedById = userId,
                CreatedByName = userName
            };

            _context.LeadComments.Add(newComment);
            await _context.SaveChangesAsync();

            return new JsonResult(new { 
                success = true, 
                comment = new {
                    id = newComment.Id,
                    text = newComment.Comment,
                    createdBy = newComment.CreatedByName,
                    createdAt = newComment.CreatedAt.ToString("dd/MM/yyyy HH:mm")
                }
            });
        }
    }
} 