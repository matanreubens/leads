using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Leads.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Text.Json;
using Leads.Asset;
using Microsoft.Extensions.Logging;

namespace Leads.Pages.Leads
{
    [AllowAnonymous]
    public class CreateModel : PageModel
    {
        private readonly LeadsDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public CreateModel(LeadsDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [BindProperty]
        public Lead Lead { get; set; } = default!;
        public SelectList InsuranceTypes { get; set; }
        public string AgentName { get; set; }
        [BindProperty]
        public string PublicId { get; set; }

        [BindProperty]
        public List<IFormFile> Files { get; set; }

        [BindProperty]
        public InsuranceDataViewModel InsuranceData { get; set; } = new InsuranceDataViewModel();

        public async Task<IActionResult> OnGetAsync([FromRoute] string agentPublicId = null)
        {
            // If no agentPublicId is provided, check if the user is a logged-in agent
            PublicId = "";
            if (string.IsNullOrEmpty(agentPublicId) && User.Identity.IsAuthenticated)
            {
                var currentAgentId = int.Parse(User.FindFirst("AgentId")?.Value ?? "0");
                var currentAgent = await _context.Agents.FirstOrDefaultAsync(a => a.Id == currentAgentId);
                if (currentAgent != null)
                {
                    AgentName = currentAgent.FullName;
                    Lead = new Lead { AgentId = currentAgent.Id };
                }
                else
                {
                    return NotFound();
                }
            }
            else if (!string.IsNullOrEmpty(agentPublicId))
            {
                // Existing logic for public link
                if (!Guid.TryParse(agentPublicId, out _))
                {
                    return NotFound();
                }
                PublicId = agentPublicId;
                var agent = await _context.Agents.FirstOrDefaultAsync(a => a.PublicId == agentPublicId);
                if (agent == null)
                {
                    return NotFound();
                }

                AgentName = agent.FullName;
                Lead = new Lead { AgentId = agent.Id };
            }
            else
            {
                return NotFound();
            }

            InsuranceTypes = new SelectList(new[] { 
                "ביטוח חיים", "ביטוח בריאות", "ביטוח רכב", "ביטוח דירה", 
                "ביטוח עסק", "ביטוח משכנתא", "ביטוח תאונות אישיות", "אחר" 
            });

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Lead.FirstName)|| string.IsNullOrWhiteSpace(Lead.LastName)|| string.IsNullOrWhiteSpace(Lead.Phone))
                {
                    var agentForName = await _context.Agents.FindAsync(Lead.AgentId);
                    AgentName = agentForName?.FullName;
                    InsuranceTypes = new SelectList(new[] { 
                        "ביטוח חיים", "ביטוח בריאות", "ביטוח רכב", "ביטוח דירה", 
                        "ביטוח עסק", "ביטוח משכנתא", "ביטוח תאונות אישיות", "אחר" 
                    });
                    return Page();
                }

                // עדכון פרטי הביטוח בליד עצמו
                if (Lead.InsuranceType == "ביטוח דירה")
                {
                    Lead.Address = InsuranceData.Address;
                    Lead.HomeInsuranceType = InsuranceData.HomeInsuranceType;
                    Lead.ResidenceType = InsuranceData.ResidenceType;
                    Lead.HomeSize = InsuranceData.HomeSize;
                    Lead.ContentInsuranceAmount = InsuranceData.ContentInsuranceAmount;
                    Lead.HasJewelry = InsuranceData.HasJewelry;
                    Lead.MortgageBank = InsuranceData.MortgageBank;
                }
                else if (Lead.InsuranceType == "ביטוח רכב")
                {
                    Lead.Address = InsuranceData.Address;
                    Lead.OwnerBirthDate = InsuranceData.OwnerBirthDate;
                    Lead.PolicyStartDate = InsuranceData.PolicyStartDate;
                    Lead.DrivingLicenseYears = InsuranceData.DrivingLicenseYears;
                    Lead.LicensePlateNumber = InsuranceData.LicensePlateNumber;
                    Lead.VehicleType = InsuranceData.VehicleType;
                    Lead.InsurancePremium = InsuranceData.InsurancePremium;
                    Lead.LienCompany = InsuranceData.LienCompany;
                    Lead.VehicleYear = InsuranceData.VehicleYear;
                    Lead.VehicleSecurity = InsuranceData.VehicleSecurity;
                    Lead.HasInsuranceHistory = InsuranceData.HasInsuranceHistory;
                    Lead.InsuranceHistoryYears = InsuranceData.InsuranceHistoryYears;
                    Lead.DriverType = InsuranceData.DriverType;
                    Lead.CarInsuranceType = InsuranceData.CarInsuranceType;
                }
                Lead.Notes = $"{Lead.Notes}";
                Lead.Status = "ליד חדש";
                _context.Leads.Add(Lead);
                await _context.SaveChangesAsync();

                // הוספת הקשר בין הליד למנהל הנוכחי של הסוכן
                var currentAdmin = await _context.AgentToAdmins
                    .Where(ata => ata.AgentId == Lead.AgentId)
                    .OrderByDescending(ata => ata.Id)  // מניח שID גבוה יותר = רשומה חדשה יותר
                    .Select(ata => ata.AdminId)
                    .FirstOrDefaultAsync();

                if (currentAdmin != 0)  // אם יש מנהל נוכחי
                {
                    if (currentAdmin == 1)
                    {
                        currentAdmin = Lead.AgentId.Value;
                    }
                    _context.LeadToAdmins.Add(new LeadToAdmin
                    {
                        LeadId = Lead.Id,
                        AdminId = currentAdmin
                    });
                    await _context.SaveChangesAsync();
                }

                // טיפול בקובץ PDF אם הועלה
                if (Files != null && Files.Any())
                {
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
                    Directory.CreateDirectory(uploadsFolder); // יצירת תיקייה אם לא קיימת

                    foreach (var file in Files)
                    {
                        var fileName = Path.GetFileName(file.FileName);
                        var uniqueFileName = $"{Guid.NewGuid()}_{fileName}";
                        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(fileStream);
                        }

                        var leadDocument = new LeadDocument
                        {
                            LeadId = Lead.Id,
                            FileName = fileName,
                            FilePath = $"/uploads/{uniqueFileName}",
                            UploadDate = DateTime.Now
                        };

                        _context.LeadDocuments.Add(leadDocument);
                    }
                }

                await _context.SaveChangesAsync();
                var admin = _context.Agents.Where(a => (a.Id == currentAdmin && a.IsAdmin.Value)).FirstOrDefault();
                if (admin != null)
                {                    
                    await Utils.SendNewLeadEmail(admin.FullName,admin.Email, Lead);
                }
                TempData["SuccessMessage"] = "הליד נוצר בהצלחה!";
                return RedirectToPage("/ThankYou", new { PublicId });
            }
            catch (Exception ex)
            {
                // טיפול שגיאה
                ModelState.AddModelError(string.Empty, "אירעה שגיאה בעת יצירת הליד. אנא נסה מאוחר יותר או צור קשר עם מנהל המערכת.");
                return Page();
            }
        }
    }

    public class InsuranceDataViewModel
    {
        // שדות ביטוח דירה
        public string? Address { get; set; }
        public string? HomeInsuranceType { get; set; }
        public string? ResidenceType { get; set; }
        public int? HomeSize { get; set; }
        public decimal? ContentInsuranceAmount { get; set; }
        public bool? HasJewelry { get; set; }
        public string? MortgageBank { get; set; }

        // שדות ביטוח רכב
        public DateTime? OwnerBirthDate { get; set; }
        public DateTime? PolicyStartDate { get; set; }
        public int? DrivingLicenseYears { get; set; }
        public string? LicensePlateNumber { get; set; }
        public string? VehicleType { get; set; }
        public string? InsurancePremium { get; set; }
        public string? LienCompany { get; set; }
        public int? VehicleYear { get; set; }
        public string? VehicleSecurity { get; set; }
        public bool? HasInsuranceHistory { get; set; }
        public string? InsuranceHistoryYears { get; set; }
        public string? DriverType { get; set; }
        public string? CarInsuranceType { get; set; }
    }
} 