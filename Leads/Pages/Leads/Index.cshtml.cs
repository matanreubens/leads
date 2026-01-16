using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Leads.Models;
using Microsoft.AspNetCore.Authorization;
using System.Net.Mail;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;
using System;
using Leads.Asset;

namespace Leads.Pages.Leads
{
    public class ChangeStatusModel
    {
        public int LeadId { get; set; }
        public string Status { get; set; }
    }

    public class LeadViewModel
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string IdNumber { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
        public int? AgentId { get; set; }
        public string InsuranceType { get; set; }
        public string AgentName { get; set; }
        public string AdminName { get; set; }
        public DateTime CreatedAt { get; set; }
        public string DocumentPath { get; set; }
    }

    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly LeadsDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<IndexModel> _logger;
        private readonly IAntiforgery _antiforgery;

        public IndexModel(LeadsDbContext context, IConfiguration configuration, ILogger<IndexModel> logger, IAntiforgery antiforgery)
        {
            _context = context;
            _configuration = configuration;
            _logger = logger;
            _antiforgery = antiforgery;
        }

        public IList<Lead> Leads { get; set; } = default!;
        public IList<Agent> Agents { get; set; } = default!;
        public IList<Agent> AgentDetails { get; set; } = default!;
        public Dictionary<int, string> AgentNames { get; set; } = new Dictionary<int, string>();
        public Dictionary<int, string> AdminNames { get; set; } = new Dictionary<int, string>();
        public Dictionary<int, int> LeadAdmins { get; set; } = new Dictionary<int, int>();
        public int? AgentId { get; set; }
        public string Status { get; set; }
        public string InsuranceType { get; set; }
        public string AgentName { get; set; }
        public string AgentPublicId { get; set; }
        public bool IsAdmin { get; set; }
        public SelectList AgentsList { get; set; }
        public SelectList StatusList { get; set; }
        public Dictionary<int, List<LeadDocument>> LeadDocuments { get; set; } = new Dictionary<int, List<LeadDocument>>();

        public string GetStatusColor(string status) => status switch
        {
            "ליד חדש" => "bg-danger text-black",
            "לא מעוניין" => "bg-danger text-black",
            "נסגר" => "bg-success text-black",
            "בטיפול" => "bg-warning",
            "המתנה לחזרה" => "bg-info text-black",
            "בקשה פגישה" => "bg-primary text-black",
            "נקבעה פגישה" => "bg-success text-black",
            "לחזור בהמשך" => "bg-secondary text-black",
            "מספר שגוי" => "bg-dark text-black",
            "מחכה למידע" => "bg-warning",
            "לא רלוונטי" => "bg-danger text-black",
            "לא חוקי" => "bg-dark text-black",
            _ => ""
        };

        public async Task OnGetAsync(int? agentId, string status)
        {
            try 
            {
                var query = _context.Leads.AsQueryable();

                // Filter out completed/closed leads
                var completedStatuses = new[] { "לא רלוונטי", "לא מעוניין", "נסגר", "הושלם" };
                query = query.Where(l => !completedStatuses.Contains(l.Status));

                // Rest of your existing filtering logic
                if (!User.IsInRole("Admin") && !User.IsInRole("SuperAdmin"))
                {
                    var currentAgentId = int.Parse(User.FindFirst("AgentId")?.Value ?? "0");
                    query = query.Where(l => l.AgentId == currentAgentId);
                }

                // בדיקת תפקיד המשתמש
                var isAdmin = User.IsInRole("Admin");
                var isSuperAdmin = User.IsInRole("SuperAdmin");
                var userId = int.Parse(User.FindFirst("AgentId")?.Value ?? "0");

                _logger.LogInformation($"User Roles - Admin: {isAdmin}, SuperAdmin: {isSuperAdmin}, UserId: {userId}");

                // קבלת רשימת הלידים והסוכנים של המנהל
                if (isAdmin && !isSuperAdmin)
                {
                    // קבלת הלידים שמשויכים ישירות למנהל
                    var adminLeads = await _context.LeadToAdmins
                        .Where(la => la.AdminId == userId)
                        .Select(la => la.LeadId)
                        .ToListAsync();

                    // קבלת הסוכנים של המנהל
                    var adminAgents = await _context.AgentToAdmins
                        .Where(a => a.AdminId == userId)
                        .Select(a => a.AgentId)
                        .ToListAsync();

                    _logger.LogInformation($"Admin {userId} has {adminLeads.Count()} direct leads and {adminAgents.Count} agents");

                    // הגבלת הלידים רק לאלו ששייכים למנהל ישירות או דרך הסוכנים שלו
                    query = query.Where(l => 
                        adminLeads.Contains(l.Id) 
                    );

                    // הפעלת פילטר סוכן
                    if (agentId.HasValue)
                    {
                        _logger.LogInformation($"Filtering by agent ID: {agentId}");
                        // בדיקה שהסוכן שייך למנהל הנוכחי
                        //if (!adminAgents.Contains(agentId.Value))
                        //{
                        //    _logger.LogWarning($"Admin {userId} tried to access leads of unauthorized agent {agentId}");
                        //    // אם הסוכן לא שייך למנהל, נחזיר רשימה ריקה
                        //    Leads = new List<Lead>();
                        //    Agents = new List<Agent>();
                        //    return;
                        //}
                        //query = query.Where(l => l.AgentId == agentId);
                    }

                    // טעינת רשימת הסוכנים של המנהל
                    Agents = await _context.Agents
                        .Where(a => adminAgents.Contains(a.Id))
                        .ToListAsync();

                    // טעינת פרטי הסוכנים המלאים
                    AgentDetails = await _context.Agents
                        .Where(a => adminAgents.Contains(a.Id))
                        .ToListAsync();
                }
                else if (!isAdmin && !isSuperAdmin)
                {
                    // סוכן רגיל רואה רק את הלידים שלו
                    query = query.Where(l => l.AgentId == userId);

                    // סוכן רגיל רואה רק את עצמו
                    Agents = await _context.Agents
                        .Where(a => a.Id == userId)
                        .ToListAsync();

                    AgentDetails = Agents;
                }
                else // SuperAdmin
                {
                    // מנהל-על רואה את כל הלידים והסוכנים
                    Agents = await _context.Agents.ToListAsync();
                    AgentDetails = Agents;
                }

                // הפעלת פילטר סטטוס
                if (!string.IsNullOrEmpty(status))
                {
                    _logger.LogInformation($"Filtering by status: {status}");
                    query = query.Where(l => l.Status == status);
                }

                // מיון לפי תאריך יצירה (חדש לישן)
                query = query.OrderByDescending(l => l.CreatedAt);

                // טעינת הלידים
                Leads = await query.ToListAsync();
                _logger.LogInformation($"Found {Leads.Count} leads after filtering");

                // טעינת הקבצים של כל הלידים
                var documents = await _context.LeadDocuments
                    .Where(d => Leads.Select(l => l.Id).Contains(d.LeadId))
                    .ToListAsync();

                // ארגון הקבצים לפי ליד
                foreach (var doc in documents)
                {
                    if (!LeadDocuments.ContainsKey(doc.LeadId))
                    {
                        LeadDocuments[doc.LeadId] = new List<LeadDocument>();
                    }
                    LeadDocuments[doc.LeadId].Add(doc);
                }

                // יצירת מילון של שמות סוכנים
                AgentNames = Agents.ToDictionary(a => a.Id, a => a.FullName ?? "לא ידוע");

                // טעינת הקשרים בין לידים למנהלים
                var leadAdminRelations = await _context.LeadToAdmins.ToListAsync();
                LeadAdmins = leadAdminRelations.ToDictionary(la => la.LeadId, la => la.AdminId);

                // טעינת שמות המנהלים
                var admins = await _context.Agents
                    .Where(a => a.IsAdmin == true)
                    .ToListAsync();
                foreach (var admin in admins)
                {
                    AdminNames[admin.Id] = admin.FullName;
                }

                // הגדרת רשימות הבחירה
                AgentsList = new SelectList(Agents, "Id", "FullName");
                StatusList = new SelectList(new[]
                {
                    "ליד חדש", "בטיפול", "הושלם", "לא רלוונטי", "לא מעוניין",
                    "נסגר", "המתנה לחזרה", "בקשה פגישה", "נקבעה פגישה",
                    "לחזור בהמשך", "מספר שגוי", "מחכה למידע"
                });

                _logger.LogInformation($"Successfully loaded page with {Leads.Count} leads");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading leads page");
                throw;
            }
        }
        public class ChangeStatusRequest
        {
            public int LeadId { get; set; }
            public string Status { get; set; }
        }
        public async Task<IActionResult> OnPostChangeStatusAsync([FromBody] ChangeStatusRequest request)//
        {
            try
            {
                _logger.LogInformation($"Attempting to change status for lead {request.LeadId} to {request.Status}");
                
                // בדיקה שהמודל תקין
                if (request.LeadId <= 0 || string.IsNullOrEmpty(request.Status))
                {
                    _logger.LogWarning("Invalid model data");
                    return BadRequest("נתונים לא תקינים");
                }

                // בדיקה שהליד קיים
                var lead = await _context.Leads.FindAsync(request.LeadId);
                if (lead == null)
                {
                    _logger.LogWarning($"Lead {request.LeadId} not found");
                    return NotFound("הליד לא נמצא");
                }

                // בדיקה שהמשתמש הוא מנהל או מנהל-על
                var isAdmin = User.IsInRole("Admin");
                var isSuperAdmin = User.IsInRole("SuperAdmin");
                
                if (!isAdmin && !isSuperAdmin)
                {
                    _logger.LogWarning("User is not an admin or super admin");
                    return Forbid();
                }

                // שמירת הסטטוס הישן לפני העדכון
                var oldStatus = lead.Status;
                
                // עדכון הסטטוס
                lead.Status = request.Status;
                await _context.SaveChangesAsync();
                
                _logger.LogInformation($"Successfully changed status for lead {request.LeadId} from {oldStatus} to {request.Status}");

                // שליחת אימייל לסוכן (אם יש)
                if (lead.AgentId.HasValue)
                {
                    var agent = await _context.Agents.FindAsync(lead.AgentId);
                    if (agent?.Email != null)
                    {
                        try
                        {
                            var leadViewModel = new LeadViewModel
                            {
                                Id = lead.Id,
                                FirstName = lead.FirstName ?? "",
                                LastName = lead.LastName ?? "",
                                Phone = lead.Phone ?? "",
                                Email = lead.Email ?? "",
                                IdNumber = lead.IdNumber ?? "",
                                InsuranceType = lead.InsuranceType ?? "",
                                Status = lead.Status ?? "",
                                Notes = lead.Notes ?? "",
                                AgentId = lead.AgentId,
                                AgentName = agent.FullName ?? "",
                                AdminName = User.Identity?.Name ?? "",
                                CreatedAt = lead.CreatedAt,
                                DocumentPath = lead.DocumentPath ?? ""
                            };

                             Utils.SendStatusChangeEmail(agent.FullName, agent.Email, new Lead() { InsuranceType=leadViewModel.InsuranceType,FirstName=leadViewModel.FirstName,LastName=leadViewModel.LastName,Phone=leadViewModel.Phone }, oldStatus ?? "", request.Status);
                            _logger.LogInformation($"Status change email sent to agent {agent.Email}");
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Failed to send status change email");
                        }
                    }
                }

                return new OkResult();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing lead status");
                return StatusCode(500, "שגיאה בעדכון הסטטוס: " + ex.Message);
            }
        }

//        private async Task SendStatusChangeEmail(string agentEmail, LeadViewModel lead, string oldStatus, string newStatus)
//        {
//            var smtpSettings = _configuration.GetSection("SmtpSettings");
//            var smtpClient = new SmtpClient(smtpSettings["Host"])
//            {
//                Port = int.Parse(smtpSettings["Port"]),
//                Credentials = new System.Net.NetworkCredential(smtpSettings["Username"], smtpSettings["Password"]),
//                EnableSsl = true,
//            };

//            var mailMessage = new MailMessage
//            {
//                From = new MailAddress(smtpSettings["FromEmail"], "מערכת ניהול לידים"),
//                Subject = "עדכון סטטוס ליד",
//                Body = $@"שלום {lead.AgentName},

//הסטטוס של הליד {lead.FirstName} {lead.LastName} שונה מ-{oldStatus} ל-{newStatus}.

//פרטי הליד:
//שם: {lead.FirstName} {lead.LastName}
//טלפון: {lead.Phone}
//סוג ביטוח: {lead.InsuranceType}

//בברכה,
//מערכת ניהול לידים",
//                IsBodyHtml = false,
//            };
//            mailMessage.To.Add(agentEmail);

//            try
//            {
//                //await smtpClient.SendMailAsync(mailMessage);
//            }
//            catch (Exception ex)
//            {

//            }
//            //await smtpClient.SendMailAsync(mailMessage);
//        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var lead = await _context.Leads.FindAsync(id);
            
            if (lead == null)
            {
                return NotFound();
            }

            // בדיקת הרשאות
            if (!User.IsInRole("Admin") && !User.IsInRole("SuperAdmin"))
            {
                return Forbid();
            }

            try
            {
                // מחיקת כל הקשרים של הליד
                var leadRelations = await _context.LeadToAdmins
                    .Where(lta => lta.LeadId == id)
                    .ToListAsync();
                _context.LeadToAdmins.RemoveRange(leadRelations);

                // מחיקת הליד
                _context.Leads.Remove(lead);
                await _context.SaveChangesAsync();

                return new JsonResult(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting lead");
                return new JsonResult(new { success = false, message = "אירעה שגיאה במחיקת הליד" });
            }
        }
    }
} 