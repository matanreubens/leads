using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Leads.Models;
using Microsoft.AspNetCore.Authorization;
using System.IO;

namespace Leads.Pages.Leads
{
    [Authorize]
    public class HistoryModel : PageModel
    {
        private readonly LeadsDbContext _context;
        private readonly ILogger<HistoryModel> _logger;

        public HistoryModel(LeadsDbContext context, ILogger<HistoryModel> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IList<Lead> Leads { get; set; } = default!;
        public Dictionary<int, string> AgentNames { get; set; } = new Dictionary<int, string>();
        public Dictionary<int, string> AdminNames { get; set; } = new Dictionary<int, string>();
        public Dictionary<int, int> LeadAdmins { get; set; } = new Dictionary<int, int>();
        public Dictionary<int, List<LeadDocument>> LeadDocuments { get; set; } = new Dictionary<int, List<LeadDocument>>();

        public async Task OnGetAsync()
        {
            try
            {
                _logger.LogInformation("Starting to load historical leads");

                // Load agent names first
                var agents = await _context.Agents.ToListAsync();
                foreach (var agent in agents)
                {
                    AgentNames[agent.Id] = agent.FullName;
                }

                // Load admin names
                var admins = await _context.Agents.Where(a => a.IsAdmin.Value).ToListAsync();
                foreach (var admin in admins)
                {
                    AdminNames[admin.Id] = admin.FullName;
                }

                // Build the leads query
                var query = _context.Leads.AsQueryable();

                // Filter for completed/closed leads
                var completedStatuses = new[] { "לא רלוונטי", "לא מעוניין", "נסגר", "הושלם" };
                query = query.Where(l => completedStatuses.Contains(l.Status));

                // Apply user-specific filtering only for non-admin users
                if (!User.IsInRole("Admin") && !User.IsInRole("SuperAdmin"))
                {
                    var currentAgentId = int.Parse(User.FindFirst("AgentId")?.Value ?? "0");
                    query = query.Where(l => l.AgentId == currentAgentId);
                }

                // Load leads with ordering
                Leads = await query
                    .OrderByDescending(l => l.CreatedAt)
                    .ToListAsync();

                // Load documents for completed leads
                var leadIds = Leads.Select(l => l.Id).ToList();
                var documents = await _context.LeadDocuments
                    .Where(d => leadIds.Contains(d.LeadId))
                    .ToListAsync();

                LeadDocuments = documents
                    .GroupBy(d => d.LeadId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(d => 
                        {
                            // Ensure the file path is properly constructed
                            if (!Path.IsPathRooted(d.FilePath))
                            {
                                d.FilePath = Path.Combine("/uploads", d.FilePath.TrimStart('/'));
                            }
                            return d;
                        }).ToList()
                    );

                _logger.LogInformation($"Successfully loaded {Leads.Count} historical leads with {documents.Count} documents");

                // Load lead-admin relationships
                var leadAdminRelations = await _context.LeadToAdmins
                    .Where(la => Leads.Select(l => l.Id).Contains(la.LeadId))
                    .ToListAsync();

                foreach (var relation in leadAdminRelations)
                {
                    LeadAdmins[relation.LeadId] = relation.AdminId;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading leads history page");
                throw;
            }
        }

        public string GetStatusColor(string status) => status switch
        {
            "ליד חדש" => "primary",
            "בטיפול" => "info",
            "הושלם" => "success",
            "לא רלוונטי" => "danger",
            "לא מעוניין" => "warning",
            "נסגר" => "secondary",
            "המתנה לחזרה" => "info",
            "בקשה פגישה" => "primary",
            "נקבעה פגישה" => "success",
            "לחזור בהמשך" => "warning",
            "מספר שגוי" => "danger",
            "מחכה למידע" => "info",
            _ => "secondary"
        };
    }
} 