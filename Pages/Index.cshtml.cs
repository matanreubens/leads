using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Leads.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Leads.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly LeadsDbContext _context;

        public IndexModel(ILogger<IndexModel> logger, LeadsDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IList<Lead> Leads { get; set; } = new List<Lead>();

        public async Task OnGetAsync()
        {
            // Load your leads data here
            Leads = await _context.Leads
                .OrderByDescending(l => l.CreatedAt)
                .ToListAsync();
        }
    }
} 