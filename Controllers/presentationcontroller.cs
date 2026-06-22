using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using FYPProject.Data;
using FYPProject.Services;
using Microsoft.EntityFrameworkCore;

namespace FYPProject.Controllers
{
    [Authorize]
    public class PresentationController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IExportService _exportService;

        public PresentationController(ApplicationDbContext context, IExportService exportService)
        {
            _context = context;
            _exportService = exportService;
        }

        [HttpPost]
        public async Task<IActionResult> ExportToPpt(int id)
        {
            try
            {
                var fileBytes = await _exportService.ExportToPptx(id.ToString());
                var presentation = await _context.Presentations.FindAsync(id);
                var fileName = presentation != null ? $"{presentation.Title}.pptx" : $"Presentation_{id}.pptx";
                
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.presentationml.presentation", fileName);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error exporting to PPTX: {ex.Message}");
            }
        }
    }
}