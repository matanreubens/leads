using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Leads.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Leads.Pages.Agents
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly LeadsDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(LeadsDbContext context, IHttpContextAccessor httpContextAccessor, ILogger<IndexModel> logger)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        public IList<Agent> Agents { get; set; } = default!;

        private int GetCurrentAgentId()
        {
            var agentIdClaim = _httpContextAccessor.HttpContext?.User.FindFirst("AgentId");
            return int.Parse(agentIdClaim?.Value ?? "0");
        }

        public async Task OnGetAsync()
        {
            var currentAgentId = GetCurrentAgentId();
            var currentAgent = await _context.Agents.FindAsync(currentAgentId);
            // מצא את כל הסוכנים שמשויכים למנהל הנוכחי
            Agents = await _context.AgentToAdmins
                .Where(ata => ata.AdminId == currentAgentId)
                .Select(ata => ata.Agent)
                .ToListAsync();
            ViewData["agentKey"] = currentAgent.PublicId;
        }

        public async Task<IActionResult> OnPostAsync([FromForm] Agent agent)
        {
            try
            {
                ModelState.Remove("Id");

                if (!ModelState.IsValid)
                {
                    await OnGetAsync();
                    return Page();
                }

                var currentAgentId = GetCurrentAgentId();

                // יצירת סוכן חדש
                if (agent.Id == 0)
                {
                    // בדיקה אם הסוכן כבר קיים לפי אימייל
                    var existingAgent = await _context.Agents
                        .FirstOrDefaultAsync(a => a.Email == agent.Email);

                    if (existingAgent != null)
                    {
                        // בדיקה אם הסוכן כבר משויך למנהל הנוכחי
                        var alreadyAssigned = await _context.AgentToAdmins
                            .AnyAsync(ata => ata.AdminId == currentAgentId && ata.AgentId == existingAgent.Id);

                        if (alreadyAssigned)
                        {
                            ModelState.AddModelError("Email", "הסוכן כבר משויך אליך");
                            await OnGetAsync();
                            return Page();
                        }

                        // אם הסוכן קיים אבל לא משויך למנהל הנוכחי, נוסיף רק את הקשר
                        var agentToAdmin = new AgentToAdmin
                        {
                            AdminId = currentAgentId,
                            AgentId = existingAgent.Id
                        };
                        _context.AgentToAdmins.Add(agentToAdmin);
                    }
                    else
                    {
                        // יצירת סוכן חדש
                        if (string.IsNullOrEmpty(agent.Password))
                        {
                            ModelState.AddModelError("Password", "סיסמא היא שדה חובה");
                            await OnGetAsync();
                            return Page();
                        }

                        agent.Password = BCrypt.Net.BCrypt.HashPassword(agent.Password);
                        agent.PublicId = Guid.NewGuid().ToString();
                        agent.IsAdmin = (agent.IsAdmin==null)?false: agent.IsAdmin;
                        agent.IsActive = true;
                        _context.Agents.Add(agent);
                        await _context.SaveChangesAsync();

                        // יצירת קשר בין המנהל לסוכן החדש
                        var agentToAdmin = new AgentToAdmin
                        {
                            AdminId = currentAgentId,
                            AgentId = agent.Id
                        };
                        _context.AgentToAdmins.Add(agentToAdmin);
                    }
                }
                else
                {
                    // עדכון סוכן קיים
                    var existingAgent = await _context.Agents.FindAsync(agent.Id);
                    var hasAccess = await _context.AgentToAdmins
                        .AnyAsync(ata => ata.AdminId == currentAgentId && ata.AgentId == agent.Id);

                    if (existingAgent == null || !hasAccess)
                    {
                        return NotFound();
                    }

                    // בדיקה אם האימייל החדש כבר קיים אצל סוכן אחר
                    if (existingAgent.Email != agent.Email)
                    {
                        var emailExists = await _context.Agents
                            .AnyAsync(a => a.Email == agent.Email && a.Id != agent.Id);
                        if (emailExists)
                        {
                            ModelState.AddModelError("Email", "האימייל כבר קיים במערכת");
                            await OnGetAsync();
                            return Page();
                        }
                    }

                    existingAgent.FullName = agent.FullName;
                    existingAgent.Phone = agent.Phone;
                    existingAgent.Email = agent.Email;

                    if (!string.IsNullOrEmpty(agent.Password))
                    {
                        existingAgent.Password = BCrypt.Net.BCrypt.HashPassword(agent.Password);
                    }

                    var isMainAdmin = currentAgentId == 1;
                    if (!isMainAdmin)
                    {
                        agent.IsAdmin = existingAgent.IsAdmin;
                    }
                    else
                    {
                        existingAgent.IsAdmin = agent.IsAdmin;
                    }
                }

                await _context.SaveChangesAsync();
                return RedirectToPage();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving agent");
                ModelState.AddModelError("", "אירעה שגיאה בשמירת הסוכן. אנא נסה שוב.");
                await OnGetAsync();
                return Page();
            }
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var agent = await _context.Agents.FindAsync(id);
            var hasAccess = await _context.AgentToAdmins
                .AnyAsync(ata => ata.AdminId == GetCurrentAgentId() && ata.AgentId == id);

            if (agent == null || !hasAccess)
            {
                return NotFound();
            }

            // מחיקת כל הקשרים של הסוכן
            var agentRelations = await _context.AgentToAdmins
                .Where(ata => ata.AgentId == id || ata.AdminId == id)
                .ToListAsync();
            _context.AgentToAdmins.RemoveRange(agentRelations);

            _context.Agents.Remove(agent);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAgentAsync(int id, string fullName, string phone, string email, decimal commissionPercentage)
        {
            var isActive = Request.Form["isActive"][0];
            var agent = await _context.Agents.FindAsync(id);
            if (agent == null)
            {
                return NotFound();
            }

            agent.FullName = fullName;
            agent.Phone = phone;
            agent.Email = email;
            agent.CommissionPercentage = commissionPercentage;
            agent.IsActive = (isActive == "on");
            try
            {
                await _context.SaveChangesAsync();
                return new JsonResult(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating agent");
                return new JsonResult(new { success = false, message = "אירעה שגיאה בעדכון הסוכן" });
            }
        }

        public async Task<IActionResult> OnPostUpdateCredentialsAsync([FromForm] string email, [FromForm] string password)
        {
            try
            {
                var currentAgentId = GetCurrentAgentId();
                var currentAgent = await _context.Agents.FindAsync(currentAgentId);

                if (currentAgent == null)
                {
                    return new JsonResult(new { success = false, message = "משתמש לא נמצא" });
                }

                // Check if email is already taken by another user
                //if (await _context.Agents.AnyAsync(a => a.Email == email && a.Id != currentAgentId))
                //{
                //    return new JsonResult(new { success = false, message = "האימייל כבר קיים במערכת" });
                //}
                if(email!=null) currentAgent.FullName = email;
                if (!string.IsNullOrEmpty(password))
                {
                    currentAgent.Password = BCrypt.Net.BCrypt.HashPassword(password);
                }

                await _context.SaveChangesAsync();
                return new JsonResult(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating credentials");
                return new JsonResult(new { success = false, message = "אירעה שגיאה בעדכון פרטי ההתחברות" });
            }
        }
    }
} 