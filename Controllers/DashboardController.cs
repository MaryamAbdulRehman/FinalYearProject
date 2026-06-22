using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FYPProject.Models;
using FYPProject.Services;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using System.Security.Claims;

namespace FYPProject.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly IPptGenerationService _pptService;
        private readonly ITextGenerationService _textGenService;
        private readonly IImageGenerationService _imageGenService;
        private readonly Data.ApplicationDbContext _context;
        private readonly ILogger<DashboardController> _logger;
        private readonly IWebHostEnvironment _env;
        private readonly IServiceScopeFactory _scopeFactory;

        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(
            IPptGenerationService pptService,
            ITextGenerationService textGenService,
            IImageGenerationService imageGenService,
            Data.ApplicationDbContext context,
            ILogger<DashboardController> logger,
            IWebHostEnvironment env,
            IServiceScopeFactory scopeFactory,
            UserManager<ApplicationUser> userManager)
        {
            _pptService = pptService;
            _textGenService = textGenService;
            _imageGenService = imageGenService;
            _context = context;
            _logger = logger;
            _env = env;
            _scopeFactory = scopeFactory;
            _userManager = userManager;
        }

        // ... existing actions ...

        [HttpGet]
        public async Task<IActionResult> Settings()
        {
            var userEmail = User.Identity?.Name;
            if (string.IsNullOrEmpty(userEmail)) return RedirectToAction("Login", "Account");

            var user = await _userManager.FindByEmailAsync(userEmail);
            
            var model = new UserSettingsViewModel
            {
                FullName = user?.FullName,
                Email = user?.Email
            };
            
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveSettings(UserSettingsViewModel model)
        {
            try
            {
                var userEmail = User.Identity?.Name;
                if (string.IsNullOrEmpty(userEmail)) return Json(new { success = false, message = "Not authenticated" });

                var user = await _userManager.FindByEmailAsync(userEmail);
                if (user != null)
                {
                    user.FullName = model.FullName;
                    // Email change is usually more complex, so we'll just update FullName for now
                    var result = await _userManager.UpdateAsync(user);
                    if (result.Succeeded)
                    {
                        return Json(new { success = true, message = "Settings updated successfully!" });
                    }
                    return Json(new { success = false, message = string.Join(", ", result.Errors.Select(e => e.Description)) });
                }
                return Json(new { success = false, message = "User not found" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving user settings");
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ============================================================
        // DASHBOARD INDEX - Shows recent projects
        // ============================================================
        public async Task<IActionResult> Index()
        {
            try
            {
                var userEmail = User.Identity?.Name ?? "anonymous";
                var presentations = await _context.Presentations
                    .Where(p => p.UserEmail == userEmail)
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(10)
                    .Select(p => new ProjectViewModel
                    {
                        Id = p.Id,
                        Title = p.Title,
                        Description = p.Topic,
                        CreatedAt = p.CreatedAt,
                        SlideCount = p.SlideCount,
                        Status = p.Status
                    })
                    .ToListAsync();

                return View(presentations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading dashboard");
                return View(new List<ProjectViewModel>());
            }
        }

        // ============================================================
        // PROJECTS - Dashboard with all projects and images
        // ============================================================
        public IActionResult Projects()
        {
            return View();
        }

        // ============================================================
        // CREATE PRESENTATION PAGE
        // ============================================================
        public IActionResult CreatePresentation()
        {
            return View(new CreatePresentationViewModel());
        }

        // ============================================================
        // GENERATE WITH AI - Main pipeline
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> GenerateWithAI(CreatePresentationViewModel model)
        {
            int savedPresentationId = 0;

            try
            {
                if (string.IsNullOrWhiteSpace(model.Topic))
                {
                    var errorMessage = "Please enter a presentation topic";
                    ModelState.AddModelError("Topic", errorMessage);
                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                        return Json(new { success = false, message = errorMessage });
                    return View("CreatePresentation", model);
                }

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anonymous";
                var userEmail = User.Identity?.Name ?? "anonymous";

                if (model.SlideCount <= 0 || model.SlideCount > 20)
                    model.SlideCount = 10;

                _logger.LogInformation($"[GenerateWithAI] Starting for topic: {model.Topic}");

                // STEP 1: Generate text content (always falls back on failure)
                PresentationContent content;
                try
                {
                    content = await _textGenService.GeneratePresentationContentAsync(
                        model.Topic, model.SlideCount, model.Description);
                }
                catch (Exception textEx)
                {
                    _logger.LogWarning(textEx, "[GenerateWithAI] AI text gen failed, using fallback");
                    content = GenerateFallbackContent(model.Topic, model.SlideCount);
                }

                if (content == null || content.Slides == null || !content.Slides.Any())
                    content = GenerateFallbackContent(model.Topic, model.SlideCount);

                _logger.LogInformation($"[GenerateWithAI] Got {content.Slides!.Count} slides");

                // STEP 2: Build slide objects
                var slides = content.Slides.Select(s => new SlideData
                {
                    id = Guid.NewGuid().ToString(),
                    title = s.Title ?? "Slide",
                    content = s.Content ?? "",
                    bulletPoints = s.BulletPoints ?? new List<string>(),
                    imageUrl = ""
                }).ToList();

                // STEP 3: Save presentation to DB (capture ID early)
                var presentation = new Presentation
                {
                    Title = content.Title ?? model.Topic,
                    Topic = model.Topic,
                    SlidesJson = JsonSerializer.Serialize(slides),
                    SlideCount = slides.Count,
                    Template = model.Template ?? "Business",
                    HasImages = model.GenerateImages,
                    UserId = userId,
                    UserEmail = userEmail,
                    CreatedAt = DateTime.UtcNow,
                    Status = "processing"
                };

                _context.Presentations.Add(presentation);
                await _context.SaveChangesAsync();
                savedPresentationId = presentation.Id;
                _logger.LogInformation($"[GenerateWithAI] Presentation saved. ID: {savedPresentationId}");

                // 🚀 SYNC GENERATION: Wait for everything to be ready before redirecting
                try
                {
                    var p = await _context.Presentations.FindAsync(savedPresentationId);
                    if (p != null)
                    {
                        var slidesList = JsonSerializer.Deserialize<List<SlideData>>(p.SlidesJson) ?? new List<SlideData>();

                        if (model.GenerateImages)
                        {
                            var imageTasks = new List<Task<(string sid, GeneratedImage? img)>>();
                            var random = new Random();
                            
                            // Pick 3 indices: Start, Middle, and End to ensure 3 images
                            var targetIndices = new List<int>();
                            if (slidesList.Count > 0) targetIndices.Add(0); // Slide 1
                            if (slidesList.Count > 2) targetIndices.Add(slidesList.Count / 2); // Middle slide
                            if (slidesList.Count > 1) {
                                int last = slidesList.Count - 1;
                                if (!targetIndices.Contains(last)) targetIndices.Add(last);
                                else if (slidesList.Count > 3) targetIndices.Add(slidesList.Count - 2);
                            }
                            
                            // Ensure we have 3 distinct indices if possible
                            while (targetIndices.Count < 3 && targetIndices.Count < slidesList.Count) {
                                int nextIdx = random.Next(0, slidesList.Count);
                                if (!targetIndices.Contains(nextIdx)) targetIndices.Add(nextIdx);
                            }

                            foreach (var index in targetIndices.OrderBy(x => x))
                            {
                                if (index < slidesList.Count)
                                {
                                    var s = slidesList[index];
                                    var prompt = $"Professional business presentation slide about {model.Topic}. Slide Title: {s.title}. High quality corporate visual.";
                                    int seed = random.Next(1, 1000000);
                                    imageTasks.Add(Task.Run(async () => {
                                        try { 
                                            var img = await _imageGenService.GenerateImageAsync(prompt, model.Style ?? "professional", 1024, 768, userId, seed);
                                            return (s.id, img);
                                        } catch { return (s.id, (GeneratedImage?)null); }
                                    }));
                                }
                            }

                            var results = await Task.WhenAll(imageTasks);
                            foreach (var (sid, img) in results)
                            {
                                if (img != null && !string.IsNullOrEmpty(img.ImageUrl))
                                {
                                    var targetSlide = slidesList.FirstOrDefault(x => x.id == sid);
                                    if (targetSlide != null) {
                                        img.PresentationId = p.Id;
                                        img.UserId = userId;
                                        img.UserEmail = userEmail;
                                        _context.GeneratedImages.Add(img);
                                        targetSlide.imageUrl = img.ImageUrl;
                                    }
                                }
                            }
                            p.SlidesJson = JsonSerializer.Serialize(slidesList);
                            await _context.SaveChangesAsync();
                        }

                        try {
                            var pptBytes = await _pptService.GeneratePptBytesAsync(p.SlidesJson, p.Title);
                            var fileName = $"Pres_{p.Id}.pptx";
                            p.FilePath = await _pptService.SavePptToFileAsync(pptBytes, fileName);
                        } catch (Exception ex) { _logger.LogError(ex, "PPTX failed"); }

                        p.Status = "completed";
                        await _context.SaveChangesAsync();
                    }
                }
                catch (Exception ex) { _logger.LogError(ex, "Media generation failed"); }

                // Return immediately for 4-5 second response time!
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return Json(new { success = true, redirectUrl = Url.Action("PresentationEditor", new { id = savedPresentationId }) });

                return RedirectToAction("PresentationEditor", new { id = savedPresentationId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[GenerateWithAI] Fatal error. savedId={savedPresentationId}");

                // If presentation was saved to DB, still redirect to editor
                if (savedPresentationId > 0)
                {
                    var editorUrl = Url.Action("PresentationEditor", "Dashboard", new { id = savedPresentationId });
                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                        return Json(new { success = true, redirectUrl = editorUrl });
                    return RedirectToAction("PresentationEditor", "Dashboard", new { id = savedPresentationId });
                }

                var errMsg = $"Generation failed: {ex.Message}";
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return Json(new { success = false, message = errMsg });

                ModelState.AddModelError(string.Empty, errMsg);
                return View("CreatePresentation", model);
            }
        }

        public async Task<IActionResult> GetPresentationStatus(int id)
        {
            try
            {
                var p = await _context.Presentations.FindAsync(id);
                if (p == null) return NotFound();

                return Json(new { 
                    id = p.Id, 
                    status = p.Status, 
                    hasImages = !string.IsNullOrEmpty(p.SlidesJson) && p.SlidesJson.Contains("\"imageUrl\":\"/GeneratedImages/"),
                    slides = p.SlidesJson
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        private PresentationContent GenerateFallbackContent(string topic, int slideCount)
        {
            var sections = new[] { 
                (t: "Overview of {0}", b: new[] { "Key concepts and foundations", "Historical background and evolution", "Current relevance in the industry" }),
                (t: "Core Components of {0}", b: new[] { "Essential building blocks", "System architecture and design", "Integration and interoperability" }),
                (t: "Benefits & Advantages", b: new[] { "Strategic business value", "Operational efficiency improvements", "Long-term competitive edge" }),
                (t: "Challenges & Limitations", b: new[] { "Critical success factors", "Potential risks and mitigation", "Common pitfalls to avoid" }),
                (t: "Future Trends in {0}", b: new[] { "Next-generation developments", "Emerging technologies and impact", "Shifting market dynamics" }),
                (t: "Implementation Roadmap", b: new[] { "Phased execution strategy", "Resource and talent requirements", "Measurement of success" }),
                (t: "Conclusion & Summary", b: new[] { "Final takeaways and insights", "Strategic recommendations", "Closing thoughts on {0}" })
            };

            var slides = new List<Slide>();
            for (int i = 0; i < slideCount; i++)
            {
                var section = sections[i % sections.Length];
                slides.Add(new Slide
                {
                    Title = string.Format(section.t, topic),
                    BulletPoints = section.b.Select(p => string.Format(p, topic)).ToList()
                });
            }
            return new PresentationContent { Title = $"{topic}: A Strategic Overview", Slides = slides };
        }

        // ============================================================
        // PRESENTATION EDITOR
        // ============================================================
        public async Task<IActionResult> PresentationEditor(int? id)
        {
            if (!id.HasValue)
                return RedirectToAction("CreatePresentation");

            try
            {
                var presentation = await _context.Presentations.FindAsync(id.Value);
                if (presentation == null)
                    return RedirectToAction("CreatePresentation");

                ViewBag.GeneratedSlides = presentation.SlidesJson;
                ViewBag.PresentationTitle = presentation.Title;
                ViewBag.Topic = presentation.Topic;
                ViewBag.PresentationId = presentation.Id;
                ViewBag.FilePath = presentation.FilePath;
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading presentation editor for ID: {Id}", id);
                return RedirectToAction("CreatePresentation");
            }
        }

        // ============================================================
        // SAVE PRESENTATION
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> SavePresentation(int? id, string title, string slides)
        {
            try
            {
                if (string.IsNullOrEmpty(slides))
                    return Json(new { success = false, message = "No slide data provided" });

                if (string.IsNullOrEmpty(title))
                    title = "Untitled Presentation";

                Presentation? presentation = null;

                if (id.HasValue && id.Value > 0)
                    presentation = await _context.Presentations.FindAsync(id.Value);

                if (presentation != null)
                {
                    presentation.Title = title;
                    presentation.SlidesJson = slides;
                    presentation.UpdatedAt = DateTime.UtcNow;
                    presentation.Status = "completed";
                    _context.Presentations.Update(presentation);
                }
                else
                {
                    presentation = new Presentation
                    {
                        Title = title,
                        Topic = title,
                        SlidesJson = slides,
                        UserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anonymous",
                        UserEmail = User.Identity?.Name ?? "anonymous",
                        CreatedAt = DateTime.UtcNow,
                        Status = "completed",
                        Template = "Business",
                        SlideCount = 0
                    };
                    _context.Presentations.Add(presentation);
                }

                await _context.SaveChangesAsync();

                // Regenerate PPTX
                try
                {
                    var pptBytes = await _pptService.GeneratePptBytesAsync(presentation.SlidesJson, presentation.Title);
                    var cleanTitle = string.Concat(presentation.Title.Split(Path.GetInvalidFileNameChars())).Replace(" ", "_");
                    var fileName = $"{cleanTitle}_{presentation.Id}.pptx";
                    var savedPath = await _pptService.SavePptToFileAsync(pptBytes, fileName);
                    presentation.FilePath = savedPath;
                    await _context.SaveChangesAsync();
                    _logger.LogInformation($"PPT regenerated after save: {savedPath}");

                    return Json(new { success = true, message = "Presentation saved and PPT generated!", id = presentation.Id, filePath = savedPath });
                }
                catch (Exception pptEx)
                {
                    _logger.LogWarning($"PPT regeneration failed but JSON was saved: {pptEx.Message}");
                    return Json(new { success = true, message = "Presentation saved (PPT regeneration failed)", id = presentation.Id, filePath = (string?)null });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save presentation");
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        // ============================================================
        // DOWNLOAD PPT (from saved file)
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> DownloadPpt(int id)
        {
            try
            {
                var presentation = await _context.Presentations.FindAsync(id);
                if (presentation == null)
                    return NotFound();

                // FORCE REGENERATION for now to ensure fixes are applied
                _logger.LogInformation($"Regenerating PPTX for ID: {id} to apply structure fixes.");
                var pptBytes = await _pptService.GeneratePptBytesAsync(presentation.SlidesJson, presentation.Title);
                var cleanTitle = string.Concat(presentation.Title.Split(Path.GetInvalidFileNameChars())).Replace(" ", "_");
                var fileName = $"{cleanTitle}_{id}.pptx";
                var savedPath = await _pptService.SavePptToFileAsync(pptBytes, fileName);
                presentation.FilePath = savedPath;
                await _context.SaveChangesAsync();

                return File(pptBytes, "application/vnd.openxmlformats-officedocument.presentationml.presentation", $"{cleanTitle}.pptx");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PPT download failed for ID: {Id}", id);
                return StatusCode(500, $"Failed to generate PPT: {ex.Message}");
            }
        }

        // ============================================================
        // EXPORT PPT (from editor - inline slides)
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> ExportToPpt([FromBody] ExportPptRequest request)
        {
            try
            {
                if (request == null || request.slides == null || !request.slides.Any())
                    return BadRequest(new { success = false, message = "No slides provided to export." });

                _logger.LogInformation($"[ExportToPpt] Exporting '{request.title}' with {request.slides.Count} slides");

                var slideDataList = request.slides.Select(s => new
                {
                    title = s.title ?? "Slide",
                    content = s.content ?? "",
                    bulletPoints = (s.bulletPoints ?? new List<string>()).ToArray(),
                    imageUrl = s.imageUrl ?? ""
                }).ToList();

                var slidesJson = JsonSerializer.Serialize(slideDataList);
                var pptBytes = await _pptService.GeneratePptBytesAsync(slidesJson, request.title ?? "Presentation");

                if (pptBytes == null || pptBytes.Length == 0)
                    throw new Exception("PPT generation returned empty content");

                _logger.LogInformation($"[ExportToPpt] Generated {pptBytes.Length} bytes");

                var cleanTitle = string.Concat((request.title ?? "Presentation").Split(Path.GetInvalidFileNameChars())).Replace(" ", "_");
                return File(pptBytes, "application/vnd.openxmlformats-officedocument.presentationml.presentation", $"{cleanTitle}.pptx");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[ExportToPpt] Failed");
                return StatusCode(500, new { success = false, message = $"Export failed: {ex.Message}" });
            }
        }

        // ============================================================
        // IMAGE GENERATION (standalone)
        // ============================================================
        public IActionResult ImageGeneration()
        {
            return View(new ImageGenerationViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> GenerateStandaloneImage(ImageGenerationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return BadRequest(ModelState);
                return View("ImageGeneration", model);
            }

            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var userEmail = User.Identity?.Name;
                int count = Math.Clamp(model.Count, 1, 4); // Reverted to max 4 as requested
                var images = new List<GeneratedImage>();
                var random = new Random();

                _logger.LogInformation($"Generating {count} standalone images sequentially for user: {userId}");
                
                // Map aspect ratio to dimensions
                int width = 1024;
                int height = 1024;
                var ar = model.AspectRatio ?? "1:1";
                if (ar == "16:9") { width = 1280; height = 720; }
                else if (ar == "4:3") { width = 1024; height = 768; }
                else if (ar == "9:16") { width = 720; height = 1280; }
                else if (ar == "3:2") { width = 1024; height = 683; }

                for (int i = 0; i < count; i++)
                {
                    var prompt = model.Prompt ?? "A professional business concept";
                    // Add slight variations for batch generation to ensure diversity while staying relevant
                    var variations = new[] { 
                        "", 
                        " high angle shot,", 
                        " close up detailed,", 
                        " cinematic wide shot,", 
                        " studio lighting," 
                    };
                    var enhancedPrompt = prompt + variations[i % variations.Length];
                    int seed = random.Next(1, 1000000);
                    
                    // Sequential execution with a small delay to avoid Pollinations.ai rate limits
                    var image = await _imageGenService.GenerateImageAsync(
                        enhancedPrompt, model.Style ?? "professional", width, height, userId, seed);
                    
                    if (image != null)
                    {
                        image.UserId = userId ?? "anonymous";
                        image.UserEmail = userEmail ?? "anonymous@example.com";
                        _context.GeneratedImages.Add(image);
                        images.Add(image);
                    }

                    // Add a 5-second delay between generations to respect Pollinations.ai rate limits
                    if (i < count - 1)
                    {
                        await Task.Delay(5000);
                    }
                }

                await _context.SaveChangesAsync();

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    // Return with full URL path
                    var response = new { 
                        success = true, 
                        images = images.Select(img => new { 
                            id = img.Id, 
                            url = img.ImageUrl ?? img.LocalPath ?? "/images/placeholder-slide.png",
                            prompt = img.Prompt 
                        }).ToList()
                    };
                    _logger.LogInformation($"Returning {images.Count} images to frontend");
                    return Json(response);
                }

                ViewBag.GeneratedImages = images;
                return View("ImageGeneration", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Standalone image generation failed");
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return Json(new { success = false, message = "Failed to generate images." });

                ModelState.AddModelError("", "Failed to generate images. Please try again.");
                return View("ImageGeneration", model);
            }
        }


        // ============================================================
        // PROJECT MANAGER
        // ============================================================
        public async Task<IActionResult> ProjectManager()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var userEmail = User.Identity?.Name;

                var viewModel = new ProjectManagerViewModel();

                // Safe presentations load (with relationships if possible)
                try
                {
                    viewModel.Presentations = await _context.Presentations
                        .Where(p => p.UserId == userId || p.UserEmail == userEmail)
                        .OrderByDescending(p => p.CreatedAt)
                        .Include(p => p.Images)
                        .AsSplitQuery()  // Fix multiple Include warning
                        .ToListAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Full presentations query failed, loading basic");
                    viewModel.Presentations = await _context.Presentations
                        .Where(p => p.UserId == userId || p.UserEmail == userEmail)
                        .OrderByDescending(p => p.CreatedAt)
                        .ToListAsync();
                }

                // Safe standalone media load
                try
                {
                    viewModel.StandaloneImages = await _context.GeneratedImages
                        .Where(g => (g.UserId == userId || g.UserEmail == userEmail) && g.PresentationId == null)
                        .OrderByDescending(g => g.CreatedAt)
                        .Take(20)
                        .ToListAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Images query failed");
                    viewModel.StandaloneImages = new List<GeneratedImage>();
                }


                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading project manager");
                return View(new ProjectManagerViewModel());
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteProject(int id)
        {
            try
            {
                var presentation = await _context.Presentations
                    .Include(p => p.Images)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (presentation == null)
                    return Json(new { success = false, message = "Project not found" });

                // Clean up associated local files
                if (!string.IsNullOrEmpty(presentation.FilePath))
                {
                    var pptPath = Path.Combine(_env.WebRootPath, presentation.FilePath.TrimStart('/'));
                    if (System.IO.File.Exists(pptPath))
                        System.IO.File.Delete(pptPath);
                }

                foreach (var img in presentation.Images)
                {
                    if (img.ImageUrl != null && img.ImageUrl.StartsWith("/"))
                    {
                        var imgPath = Path.Combine(_env.WebRootPath, img.ImageUrl.TrimStart('/'));
                        if (System.IO.File.Exists(imgPath)) System.IO.File.Delete(imgPath);
                    }
                }


                _context.Presentations.Remove(presentation);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Project deleted successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting project: {Id}", id);
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteStandaloneImage(int id)
        {
            try
            {
                var image = await _context.GeneratedImages.FindAsync(id);
                if (image == null) return Json(new { success = false, message = "Image not found" });

                if (image.ImageUrl != null && image.ImageUrl.StartsWith("/"))
                {
                    var imgPath = Path.Combine(_env.WebRootPath, image.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(imgPath)) System.IO.File.Delete(imgPath);
                }

                _context.GeneratedImages.Remove(image);
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        // Settings are handled by the SaveSettings action above
    }
}
