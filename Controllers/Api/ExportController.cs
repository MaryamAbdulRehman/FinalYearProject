using Microsoft.AspNetCore.Mvc;
using FYPProject.Models;
using FYPProject.Services;
using System.IO.Compression;

namespace FYPProject.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExportController : ControllerBase
    {
        private readonly IExportService _exportService;
        private readonly ILogger<ExportController> _logger;

        public ExportController(IExportService exportService, ILogger<ExportController> logger)
        {
            _exportService = exportService;
            _logger = logger;
        }

        [HttpGet("formats")]
        public IActionResult GetExportFormats()
        {
            try
            {
                var formats = new
                {
                    DocumentFormats = new[] { "PPTX", "PDF" },
                    ImageFormats = new[] { "PNG", "JPG", "JPEG", "BMP", "GIF" },
                    SizePresets = ImageSizePreset.GetPresets()
                };

                return Ok(formats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting export formats");
                return StatusCode(500, $"Error getting export formats: {ex.Message}");
            }
        }

        [HttpPost("presentation/{id}")]
        public async Task<IActionResult> ExportPresentation(string id, [FromBody] ExportRequestModel request)
        {
            try
            {
                byte[] fileBytes;
                string contentType;
                string fileName;

                switch (request.ExportType?.ToUpper())
                {
                    case "PPTX":
                        fileBytes = await _exportService.ExportToPptx(id);
                        contentType = "application/vnd.openxmlformats-officedocument.presentationml.presentation";
                        fileName = $"Presentation_{id}.pptx";
                        break;

                    case "PDF":
                        fileBytes = await _exportService.ExportToPdf(id, request.IncludeNotes);
                        contentType = "application/pdf";
                        fileName = $"Presentation_{id}.pdf";
                        break;

                    case "IMAGE":
                        if (request.ImageOptions == null)
                            return BadRequest("Image options are required for image export");
                        
                        fileBytes = await _exportService.ExportImages(id, request.ImageOptions);
                        contentType = "application/zip";
                        fileName = $"Presentation_Images_{id}.zip";
                        break;


                    default:
                        return BadRequest($"Unsupported export type: {request.ExportType}");
                }

                return File(fileBytes, contentType, fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting presentation {Id}", id);
                return StatusCode(500, $"Error exporting presentation: {ex.Message}");
            }
        }

        [HttpPost("slide/{presentationId}/{slideNumber}")]
        public async Task<IActionResult> ExportSlideAsImage(string presentationId, int slideNumber, [FromBody] ImageExportOptions options)
        {
            try
            {
                if (options == null)
                    options = new ImageExportOptions();

                var fileBytes = await _exportService.ExportSlideAsImage(presentationId, slideNumber, options);
                
                string contentType = options.Format?.ToUpper() switch
                {
                    "PNG" => "image/png",
                    "JPG" or "JPEG" => "image/jpeg",
                    "BMP" => "image/bmp",
                    "GIF" => "image/gif",
                    _ => "application/octet-stream"
                };

                var fileName = $"Slide_{slideNumber}_{presentationId}.{options.Format?.ToLower() ?? "png"}";
                return File(fileBytes, contentType, fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting slide {SlideNumber} from presentation {Id}", slideNumber, presentationId);
                return StatusCode(500, $"Error exporting slide: {ex.Message}");
            }
        }

        [HttpPost("batch")]
        public async Task<IActionResult> BatchExport([FromBody] BatchExportRequest request)
        {
            try
            {
                if (request?.PresentationIds == null || request.PresentationIds.Count == 0)
                    return BadRequest("No presentations provided for batch export");

                var results = new List<ExportResult>();
                
                foreach (var presentationId in request.PresentationIds)
                {
                    try
                    {
                        byte[] fileBytes;
                        string fileName;

                        switch (request.ExportType?.ToUpper())
                        {
                            case "PPTX":
                                fileBytes = await _exportService.ExportToPptx(presentationId);
                                fileName = $"Presentation_{presentationId}.pptx";
                                break;

                            case "PDF":
                                fileBytes = await _exportService.ExportToPdf(presentationId, request.IncludeNotes);
                                fileName = $"Presentation_{presentationId}.pdf";
                                break;

                            default:
                                continue;
                        }

                        results.Add(new ExportResult
                        {
                            PresentationId = presentationId,
                            FileName = fileName,
                            FileSize = fileBytes.Length,
                            Success = true
                        });
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error exporting presentation {Id} in batch", presentationId);
                        results.Add(new ExportResult
                        {
                            PresentationId = presentationId,
                            Success = false,
                            ErrorMessage = ex.Message
                        });
                    }
                }

                // Create ZIP of all exported files
                using (var memoryStream = new MemoryStream())
                {
                    using (var zipArchive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                    {
                        foreach (var result in results.Where(r => r.Success))
                        {
                            if (!string.IsNullOrEmpty(result.FileName))
                            {
                                var zipEntry = zipArchive.CreateEntry(result.FileName);
                                // In real implementation, add actual file content here
                            }
                        }
                    }

                    return File(memoryStream.ToArray(), "application/zip", 
                        $"Batch_Export_{DateTime.Now:yyyyMMdd_HHmmss}.zip");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in batch export");
                return StatusCode(500, $"Error in batch export: {ex.Message}");
            }
        }
    }

    public class BatchExportRequest
    {
        public List<string> PresentationIds { get; set; } = new();
        public string ExportType { get; set; } = "PDF";
        public bool IncludeNotes { get; set; } = false;
    }

    public class ExportResult
    {
        public string? PresentationId { get; set; }
        public string? FileName { get; set; }
        public long FileSize { get; set; }
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
