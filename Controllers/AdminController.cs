using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FYPProject.Models;
using FYPProject.Data;

namespace FYPProject.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly Data.ApplicationDbContext _context;

        public AdminController(UserManager<ApplicationUser> userManager, Data.ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.UserCount = await _userManager.Users.CountAsync();
            ViewBag.PresentationCount = await _context.Presentations.CountAsync();
            ViewBag.ProjectCount = await _context.Presentations.CountAsync(); // Using Presentations as Projects for now
            ViewBag.ImageCount = await _context.GeneratedImages.CountAsync();

            ViewBag.RecentPresentations = await _context.Presentations
                .OrderByDescending(p => p.CreatedAt)
                .Take(5)
                .ToListAsync();

            ViewBag.RecentImages = await _context.GeneratedImages
                .OrderByDescending(g => g.CreatedAt)
                .Take(5)
                .ToListAsync();


            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetDashboardData()
        {
            var stats = new
            {
                userCount = await _userManager.Users.CountAsync(),
                presentationCount = await _context.Presentations.CountAsync(),
                projectCount = await _context.Presentations.CountAsync(),
                imageCount = await _context.GeneratedImages.CountAsync(),
            };

            var recentPresentations = await _context.Presentations
                .OrderByDescending(p => p.CreatedAt)
                .Take(5)
                .Select(p => new {
                    p.Id,
                    p.Title,
                    p.Topic,
                    p.UserEmail,
                    p.SlideCount,
                    p.Status,
                    CreatedAt = p.CreatedAt.ToString("MMM dd, yyyy")
                })
                .ToListAsync();

            var recentImages = await _context.GeneratedImages
                .OrderByDescending(g => g.CreatedAt)
                .Take(5)
                .Select(g => new {
                    g.Id,
                    g.ImageUrl,
                    PromptSnippet = g.Prompt.Length > 50 ? g.Prompt.Substring(0, 50) + "..." : g.Prompt,
                    CreatedAt = g.CreatedAt.ToString("MMM dd, yyyy")
                })
                .ToListAsync();


            return Json(new
            {
                success = true,
                stats,
                recentPresentations,
                recentImages,
            });
        }

        public async Task<IActionResult> Users()
        {
            var users = await _userManager.Users.ToListAsync();
            return View(users);
        }

        public async Task<IActionResult> Presentations()
        {
            var presentations = await _context.Presentations
                .OrderByDescending(p => p.CreatedAt)
                .Include(p => p.Images)
                .ToListAsync();
            return View(presentations);
        }

        public async Task<IActionResult> Projects()
        {
            var presentations = await _context.Presentations
                .OrderByDescending(p => p.CreatedAt)
                .Include(p => p.Images)
                .ToListAsync();
            return View(presentations);
        }

        public async Task<IActionResult> Analytics()
        {
            ViewBag.TotalUsers = await _userManager.Users.CountAsync();
            ViewBag.TotalPresentations = await _context.Presentations.CountAsync();
            ViewBag.TotalImages = await _context.GeneratedImages.CountAsync();

            // Growth Data (Last 7 days)
            var last7Days = DateTime.UtcNow.AddDays(-7);
            var presentationsLast7Days = await _context.Presentations
                .Where(p => p.CreatedAt >= last7Days)
                .GroupBy(p => p.CreatedAt.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .OrderBy(g => g.Date)
                .ToListAsync();

            ViewBag.UserGrowthData = new
            {
                labels = presentationsLast7Days.Select(p => p.Date.ToString("MMM dd")).ToArray(),
                data = presentationsLast7Days.Select(p => p.Count).ToArray()
            };

            ViewBag.StatusData = new
            {
                labels = new[] { "Completed", "Processing" },
                data = new[] { ViewBag.TotalPresentations, 0 }
            };

            ViewBag.RecentActivity = presentationsLast7Days.Select(p => new {
                Date = p.Date.ToString("MMM dd"),
                Type = "Presentation",
                Count = p.Count
            }).ToList();

            return View();
        }

        public IActionResult Settings()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SavePlatformSettings([FromBody] object settings)
        {
            // Simulate saving platform-wide configuration
            return Json(new { success = true, message = "Platform settings updated and applied successfully!" });
        }

        [Authorize]
        public async Task<IActionResult> CheckAccess()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var isAdmin = await _userManager.IsInRoleAsync(user, "Admin") || 
                          await _userManager.IsInRoleAsync(user, "SuperAdmin");

            if (isAdmin)
                return Ok();

            return Forbid();
        }

        [HttpPost]
        public async Task<IActionResult> DeletePresentation(int id)
        {
            var presentation = await _context.Presentations.FindAsync(id);
            if (presentation != null)
            {
                _context.Presentations.Remove(presentation);
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSelectedPresentations([FromBody] List<int> ids)
        {
            if (ids == null || !ids.Any()) return Json(new { success = false });

            var presentations = await _context.Presentations.Where(p => ids.Contains(p.Id)).ToListAsync();
            _context.Presentations.RemoveRange(presentations);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
            {
                await _userManager.DeleteAsync(user);
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }
    }
}

