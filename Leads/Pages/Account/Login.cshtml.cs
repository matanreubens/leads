using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Leads.Models;
using System.ComponentModel.DataAnnotations;

namespace Leads.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly LeadsDbContext _context;
        public string? ErrorMessage { get; set; }
        public string? ReturnUrl { get; set; }

        [BindProperty]
        public LoginInputModel LoginInput { get; set; }

        public LoginModel(LeadsDbContext context)
        {
            _context = context;
            LoginInput = new LoginInputModel();
        }

        public class LoginInputModel
        {
            [Required(ErrorMessage = "אימייל הוא שדה חובה")]
            [EmailAddress(ErrorMessage = "אימייל לא תקין")]
            public string Email { get; set; }

            [Required(ErrorMessage = "סיסמא היא שדה חובה")]
            public string Password { get; set; }

            [Display(Name = "זכור אותי")]
            public bool RememberMe { get; set; }
        }

        public IActionResult OnGet(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated ?? false)
            {
                return RedirectToPage("/Index");
            }

            ReturnUrl = returnUrl;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var agent = await _context.Agents.FirstOrDefaultAsync(a => a.Email == LoginInput.Email);
            if (agent == null || !BCrypt.Net.BCrypt.Verify(LoginInput.Password, agent.Password))
            {
                ModelState.AddModelError("eee", "אימייל או סיסמא שגויים");
                return Page();
            }
            if (!agent.IsActive.Value)
            {
                ModelState.AddModelError("eee", "רישיון לא בתוקף");
                return Page();
            }
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, agent.FullName ?? ""),
                new Claim(ClaimTypes.Email, agent.Email ?? ""),
                new Claim("AgentId", agent.Id.ToString()),
                new Claim(ClaimTypes.Role, agent.IsAdmin ?? false ? "Admin" : "Agent")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = LoginInput.RememberMe
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            return LocalRedirect(returnUrl ?? Url.Content("~/"));
        }
    }
} 