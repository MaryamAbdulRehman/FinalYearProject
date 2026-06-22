using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using FYPProject.Data;
using FYPProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace FYPProject.Controllers.Api
{
    [ApiController]
    [Route("api/projects")]
    [Authorize]
    public class ProjectsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ProjectsApiController> _logger;

        public ProjectsApiController(
            ApplicationDbContext context,
            ILogger<ProjectsApiController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Get current user's ID from claims
        /// </summary>
        private string? GetCurrentUserId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }

        /// <summary>
        /// Get all projects (presentations) for current user
        /// </summary>
        [HttpGet("presentations")]
        public async Task<IActionResult> GetPresentations()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { error = "User not authenticated" });
                }

                var presentations = await _context.Presentations
                    .Where(p => p.UserId == userId)
                    .OrderByDescending(p => p.UpdatedAt ?? p.CreatedAt)
                    .Select(p => new
                    {
                        id = p.Id,
                        title = p.Title,
                        topic = p.Topic,
                        status = p.Status,
                        slideCount = p.SlideCount,
                        hasImages = p.HasImages,
                        createdAt = p.CreatedAt,
                        updatedAt = p.UpdatedAt
                    })
                    .ToListAsync();

                _logger.LogInformation($"🎨 Retrieved {presentations.Count} presentations for user {userId}");
                return Ok(presentations);
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error fetching presentations: {ex.Message}");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Get all images for current user
        /// </summary>
        [HttpGet("images")]
        public async Task<IActionResult> GetImages()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { error = "User not authenticated" });
                }

                var images = await _context.GeneratedImages
                    .Where(i => i.UserId == userId)
                    .OrderByDescending(i => i.CreatedAt)
                    .Select(i => new
                    {
                        id = i.Id,
                        prompt = i.Prompt,
                        imageUrl = i.ImageUrl ?? i.LocalPath,
                        style = i.Style,
                        width = i.Width,
                        height = i.Height,
                        aspectRatio = i.AspectRatio,
                        status = i.Status,
                        presentationId = i.PresentationId,
                        createdAt = i.CreatedAt
                    })
                    .ToListAsync();

                _logger.LogInformation($"🎨 Retrieved {images.Count} images for user {userId}");
                return Ok(images);
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error fetching images: {ex.Message}");
                return StatusCode(500, new { error = ex.Message });
            }
        }


        /// <summary>
        /// Get images for specific presentation
        /// </summary>
        [HttpGet("presentations/{presentationId}/images")]
        public async Task<IActionResult> GetPresentationImages(int presentationId)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { error = "User not authenticated" });
                }

                // Verify presentation belongs to user
                var presentation = await _context.Presentations
                    .FirstOrDefaultAsync(p => p.Id == presentationId && p.UserId == userId);

                if (presentation == null)
                {
                    return NotFound(new { error = "Presentation not found" });
                }

                var images = await _context.GeneratedImages
                    .Where(i => i.PresentationId == presentationId)
                    .OrderByDescending(i => i.CreatedAt)
                    .Select(i => new
                    {
                        id = i.Id,
                        prompt = i.Prompt,
                        imageUrl = i.ImageUrl ?? i.LocalPath,
                        style = i.Style,
                        status = i.Status,
                        createdAt = i.CreatedAt
                    })
                    .ToListAsync();

                return Ok(images);
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error fetching presentation images: {ex.Message}");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Delete a presentation (soft delete)
        /// </summary>
        [HttpDelete("presentations/{presentationId}")]
        public async Task<IActionResult> DeletePresentation(int presentationId)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { error = "User not authenticated" });
                }

                var presentation = await _context.Presentations
                    .FirstOrDefaultAsync(p => p.Id == presentationId && p.UserId == userId);

                if (presentation == null)
                {
                    return NotFound(new { error = "Presentation not found" });
                }

                // Mark as deleted
                presentation.Status = "deleted";
                presentation.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                _logger.LogInformation($"🗑️ Presentation {presentationId} marked as deleted");

                return Ok(new { status = "success", message = "Presentation deleted" });
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error deleting presentation: {ex.Message}");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Delete an image
        /// </summary>
        [HttpDelete("images/{imageId}")]
        public async Task<IActionResult> DeleteImage(int imageId)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { error = "User not authenticated" });
                }

                var image = await _context.GeneratedImages
                    .FirstOrDefaultAsync(i => i.Id == imageId && i.UserId == userId);

                if (image == null)
                {
                    return NotFound(new { error = "Image not found" });
                }

                _context.GeneratedImages.Remove(image);
                await _context.SaveChangesAsync();
                _logger.LogInformation($"🗑️ Image {imageId} deleted");

                return Ok(new { status = "success", message = "Image deleted" });
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error deleting image: {ex.Message}");
                return StatusCode(500, new { error = ex.Message });
            }
        }


        /// <summary>
        /// Update presentation status/info
        /// </summary>
        [HttpPut("presentations/{presentationId}")]
        public async Task<IActionResult> UpdatePresentation(int presentationId, [FromBody] UpdatePresentationRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { error = "User not authenticated" });
                }

                var presentation = await _context.Presentations
                    .FirstOrDefaultAsync(p => p.Id == presentationId && p.UserId == userId);

                if (presentation == null)
                {
                    return NotFound(new { error = "Presentation not found" });
                }

                if (!string.IsNullOrEmpty(request.Title))
                    presentation.Title = request.Title;

                if (!string.IsNullOrEmpty(request.Topic))
                    presentation.Topic = request.Topic;

                if (!string.IsNullOrEmpty(request.Status))
                    presentation.Status = request.Status;

                presentation.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                _logger.LogInformation($"✏️ Presentation {presentationId} updated");

                return Ok(new { status = "success", message = "Presentation updated", presentation });
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error updating presentation: {ex.Message}");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Update image metadata and properties
        /// </summary>
        [HttpPut("images/{imageId}")]
        public async Task<IActionResult> UpdateImage(int imageId, [FromBody] UpdateImageRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { error = "User not authenticated" });
                }

                var image = await _context.GeneratedImages
                    .FirstOrDefaultAsync(i => i.Id == imageId && i.UserId == userId);

                if (image == null)
                {
                    return NotFound(new { error = "Image not found" });
                }

                // Update editable properties
                if (!string.IsNullOrEmpty(request.Prompt))
                    image.Prompt = request.Prompt;

                if (!string.IsNullOrEmpty(request.Style))
                    image.Style = request.Style;

                if (request.Width.HasValue && request.Width.Value > 0)
                    image.Width = request.Width.Value;

                if (request.Height.HasValue && request.Height.Value > 0)
                    image.Height = request.Height.Value;

                if (!string.IsNullOrEmpty(request.AspectRatio))
                    image.AspectRatio = request.AspectRatio;

                await _context.SaveChangesAsync();
                _logger.LogInformation($"✏️ Image {imageId} updated");

                return Ok(new { status = "success", message = "Image updated", image });
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error updating image: {ex.Message}");
                return StatusCode(500, new { error = ex.Message });
            }
        }


        /// <summary>
        /// Get dashboard summary (total counts)
        /// </summary>
        [HttpGet("summary")]
        public async Task<IActionResult> GetDashboardSummary()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { error = "User not authenticated" });
                }

                var presentationCount = await _context.Presentations
                    .Where(p => p.UserId == userId && p.Status != "deleted")
                    .CountAsync();

                var imageCount = await _context.GeneratedImages
                    .Where(i => i.UserId == userId)
                    .CountAsync();


                var summary = new
                {
                    presentations = presentationCount,
                    images = imageCount,
                    total = presentationCount + imageCount
                };

                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error getting dashboard summary: {ex.Message}");
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }

    /// <summary>
    /// Request model for updating presentation
    /// </summary>
    public class UpdatePresentationRequest
    {
        public string? Title { get; set; }
        public string? Topic { get; set; }
        public string? Status { get; set; }
    }

    /// <summary>
    /// Request model for updating image metadata
    /// </summary>
    public class UpdateImageRequest
    {
        public string? Prompt { get; set; }
        public string? Style { get; set; }
        public int? Width { get; set; }
        public int? Height { get; set; }
        public string? AspectRatio { get; set; }
    }

}
