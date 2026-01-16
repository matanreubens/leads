using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Leads.Pages
{
    [AllowAnonymous]
    public class ThankYouModel : PageModel
    {
        public async Task<IActionResult> OnGetAsync([FromRoute] string agentPublicId = null)
        {
            ViewData["plink"] = agentPublicId;
            return Page();
        }
    }
} 