using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Leads.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Hosting;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Leads.Pages.Leads
{
    [Authorize]
    public class DocumentsModel : PageModel
    {
        private readonly LeadsDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<DocumentsModel> _logger;

        public DocumentsModel(LeadsDbContext context, IWebHostEnvironment environment, ILogger<DocumentsModel> logger)
        {
            _context = context;
            _environment = environment;
            _logger = logger;
        }

        public async Task<IActionResult> OnGetDownloadAsync(int id, int fileId)
        {
            try
            {
                _logger.LogInformation($"Attempting to download file {fileId} for lead {id}");

                var document = await _context.LeadDocuments
                    .FirstOrDefaultAsync(d => d.Id == fileId && d.LeadId == id);

                if (document == null)
                {
                    _logger.LogWarning($"Document not found: FileId={fileId}, LeadId={id}");
                    return NotFound("המסמך המבוקש לא נמצא");
                }

                // Check if the current user has access to this lead's documents
                if (!User.IsInRole("Admin") && !User.IsInRole("SuperAdmin"))
                {
                    var currentAgentId = int.Parse(User.FindFirst("AgentId")?.Value ?? "0");
                    var lead = await _context.Leads.FindAsync(id);
                    if (lead?.AgentId != currentAgentId)
                    {
                        _logger.LogWarning($"Unauthorized access attempt to document: FileId={fileId}, LeadId={id}, UserId={currentAgentId}");
                        return Forbid();
                    }
                }

                var filePath = document.FilePath;
                if (!Path.IsPathRooted(filePath))
                {
                    filePath = Path.Combine(_environment.WebRootPath, filePath.TrimStart('/'));
                }

                if (!System.IO.File.Exists(filePath))
                {
                    _logger.LogError($"File not found at path: {filePath}");
                    return NotFound("הקובץ המבוקש לא נמצא במערכת");
                }

                _logger.LogInformation($"Serving file: {document.FileName}");
                var contentType = GetContentType(document.FileName);
                return PhysicalFile(filePath, contentType, document.FileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading document");
                return StatusCode(500, "אירעה שגיאה בהורדת הקובץ");
            }
        }

        private string GetContentType(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            return extension switch
            {
                ".pdf" => "application/pdf",
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".txt" => "text/plain",
                _ => "application/octet-stream",
            };
        }
    }
} 