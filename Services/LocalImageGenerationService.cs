using System;
using System.IO;
using System.Threading.Tasks;
using FYPProject.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;

namespace FYPProject.Services
{
    /// <summary>
    /// Image Generation Service using Pollinations.ai (Flux)
    /// 
    /// Primary: Pollinations.ai SDK (Flux)
    /// Fallback: Pollinations.ai API / Local models
    /// </summary>
    [System.Runtime.Versioning.SupportedOSPlatform("windows")]
    public class LocalImageGenerationService : IImageGenerationService
    {
        private readonly PythonScriptRunner _pythonRunner;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<LocalImageGenerationService> _logger;

        public LocalImageGenerationService(
            PythonScriptRunner pythonRunner,
            IWebHostEnvironment env,
            ILogger<LocalImageGenerationService> logger)
        {
            _pythonRunner = pythonRunner;
            _env = env;
            _logger = logger;
        }

        public async Task<GeneratedImage> GenerateImageAsync(
            string prompt, string style, int width, int height, string? userId = null, int? seed = null)
        {
            var imagesDir = Path.Combine(_env.WebRootPath, "GeneratedImages");
            Directory.CreateDirectory(imagesDir);

            var fileName = $"flux_{Guid.NewGuid():N}.png";
            var outputPath = Path.Combine(imagesDir, fileName);
            var webUrl = $"/GeneratedImages/{fileName}";

            _logger.LogInformation("🎨 Pollinations AI: Starting image generation");
            _logger.LogInformation($"  Prompt: {prompt}");
            _logger.LogInformation($"  Style: {style}");
            _logger.LogInformation($"  User: {userId ?? "anonymous"}");
            _logger.LogInformation($"  Output: {fileName}");
            if (seed.HasValue) _logger.LogInformation($"  Seed: {seed.Value}");

            try
            {
                // Map dimensions to aspect ratio
                string aspectRatio = GetAspectRatio(width, height);
                
                // Map style to Qwen preset
                string qwenStyle = MapStyle(style);
                
                // Determine quality based on dimensions
                string quality = DetermineQuality(width, height);

                // Build arguments for Python script
                string args = $"\"{EscapeArg(prompt)}\" " +
                              $"--output {fileName} " +
                              $"--style {qwenStyle} " +
                              $"--aspect-ratio {aspectRatio} " +
                              $"--quality {quality}";

                if (seed.HasValue)
                {
                    args += $" --seed {seed.Value}";
                }

                _logger.LogInformation("Step 1/3: Preparing generation parameters");
                _logger.LogInformation($"  Aspect Ratio: {aspectRatio}");
                _logger.LogInformation($"  Quality: {quality}");
 
                _logger.LogInformation("Step 2/3: Executing AI Pipeline (Pollinations)");
                var result = await _pythonRunner.RunScriptAsync("generate_image.py", args, 600_000); // 10 min timeout

                _logger.LogInformation($"Python script output: {result}");

                if (File.Exists(outputPath))
                {
                    var fileSize = new FileInfo(outputPath).Length;
                    _logger.LogInformation($"Step 3/3: Finalizing image");
                    _logger.LogInformation($"✅ Pollinations AI: Image created successfully: {fileName} ({fileSize / 1024}KB)");
                    
                    return MakeImage(webUrl, prompt, style, userId, "completed");
                }
                else
                {
                    _logger.LogWarning($"⚠️ Image file not found at: {outputPath}");
                    _logger.LogWarning("Generating fallback placeholder...");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Pollinations AI: Script execution failed");
                _logger.LogWarning("Falling back to placeholder image");
            }

            // Fallback: Generate placeholder
            try
            {
                GeneratePlaceholderImage(outputPath, prompt, style);
                if (File.Exists(outputPath))
                {
                    _logger.LogInformation($"✅ Placeholder image created");
                    return MakeImage(webUrl, prompt, style, userId, "placeholder");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Placeholder generation failed");
            }

            _logger.LogWarning("Using default fallback image");
            return MakeImage("/images/placeholder-slide.png", prompt, style, userId, "failed");
        }

        /// <summary>
        /// Maps custom dimensions to Qwen aspect ratio
        /// </summary>
        private string GetAspectRatio(int width, int height)
        {
            if (width == height) return "1:1";
            
            // Calculate ratio
            float ratio = (float)width / height;
            
            return ratio switch
            {
                > 1.7f => "21:9",
                > 1.5f => "16:9",
                > 1.2f => "4:3",
                < 0.6f => "9:16",
                < 0.75f => "3:4",
                _ => "16:9"
            };
        }

        /// <summary>
        /// Maps presentation style to Qwen style preset
        /// </summary>
        private string MapStyle(string style)
        {
            return style?.ToLower() switch
            {
                "professional" => "professional",
                "corporate" => "professional",
                "business" => "professional",
                "creative" => "creative",
                "digital" => "creative",
                "artistic" => "creative",
                "technical" => "technical",
                "diagram" => "technical",
                "infographic" => "technical",
                "minimal" => "minimal",
                "simple" => "minimal",
                "clean" => "minimal",
                "realistic" => "realistic",
                "photo" => "realistic",
                "photorealistic" => "realistic",
                "casual" => "casual",
                "friendly" => "casual",
                "informal" => "casual",
                "abstract" => "abstract",
                "modern" => "abstract",
                "contemporary" => "abstract",
                "education" => "education",
                "learning" => "education",
                "academic" => "education",
                _ => "professional"
            };
        }

        /// <summary>
        /// Determines generation quality based on image size
        /// </summary>
        private string DetermineQuality(int width, int height)
        {
            // Force "standard" for all local generations to ensure AI is triggered
            // previously it used "draft" for small images which bypassed AI
            return "standard";
        }

        /// <summary>
        /// Generate a styled placeholder image when Qwen generation fails
        /// </summary>
        private void GeneratePlaceholderImage(string outputPath, string prompt, string style)
        {
            try
            {
                using (var image = new System.Drawing.Bitmap(1280, 720))
                using (var graphics = System.Drawing.Graphics.FromImage(image))
                {
                    // Dark blue gradient background (Mind2Deck theme)
                    var brush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(15, 23, 42));
                    graphics.FillRectangle(brush, 0, 0, 1280, 720);

                    // Gold accent border
                    var pen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(212, 160, 23), 4);
                    graphics.DrawRectangle(pen, 20, 20, 1240, 680);

                    // Title text
                    var titleFont = new System.Drawing.Font("Segoe UI", 28, System.Drawing.FontStyle.Bold);
                    var textBrush = new System.Drawing.SolidBrush(System.Drawing.Color.White);
                    var centerFormat = new System.Drawing.StringFormat 
                    { 
                        Alignment = System.Drawing.StringAlignment.Center,
                        LineAlignment = System.Drawing.StringAlignment.Center 
                    };

                    // Draw prompt as title
                    string displayPrompt = prompt.Length > 60 
                        ? prompt.Substring(0, 57) + "..." 
                        : prompt;
                    
                    graphics.DrawString(displayPrompt, titleFont, textBrush, 
                        new System.Drawing.RectangleF(50, 200, 1180, 150), centerFormat);

                    // Style label
                    var styleFont = new System.Drawing.Font("Segoe UI", 16);
                    graphics.DrawString($"Style: {style} | Generated with Pollinations AI (Flux)", styleFont, textBrush, 
                        new System.Drawing.RectangleF(50, 600, 1180, 80), centerFormat);

                    image.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);
                    _logger.LogInformation($"Placeholder saved successfully");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate placeholder image");
                throw;
            }
        }

        /// <summary>
        /// Escape special characters for command-line arguments
        /// </summary>
        private static string EscapeArg(string s) =>
            s?.Replace("\\", "\\\\").Replace("\"", "\\\"") ?? "";

        /// <summary>
        /// Create GeneratedImage model instance
        /// </summary>
        private GeneratedImage MakeImage(
            string url, string prompt, string style, string? userId, string status) =>
            new()
            {
                ImageUrl  = url,
                Prompt    = prompt,
                Style     = style,
                CreatedAt = DateTime.UtcNow,
                UserId    = userId ?? "anonymous",
                UserEmail = userId ?? "anonymous",
                Status    = status
            };
    }
}
