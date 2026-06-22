using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;
using Microsoft.Extensions.Logging;
using FYPProject.Models;
using FYPProject.Data;
using Microsoft.EntityFrameworkCore;

namespace FYPProject.Services
{
    /// <summary>
    /// Service for generating images for presentation slides using generate_presentation_images.py
    /// Integrates Pollinations AI (Flux) with presentation slide content
    /// </summary>
    public class PresentationImageGenerationService
    {
        private readonly ILogger<PresentationImageGenerationService> _logger;
        private readonly ApplicationDbContext _context;
        private readonly PythonScriptRunner _pythonRunner;
        private readonly string _pythonScriptsPath;
        private readonly string _wwwRootPath;

        public PresentationImageGenerationService(
            ILogger<PresentationImageGenerationService> logger,
            ApplicationDbContext context,
            PythonScriptRunner pythonRunner)
        {
            _logger = logger;
            _context = context;
            _pythonRunner = pythonRunner;
            _pythonScriptsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PythonScripts");
            _wwwRootPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "wwwroot");
        }

        /// <summary>
        /// Generate images for all slides in a presentation
        /// </summary>
        /// <param name="presentationId">ID of the presentation</param>
        /// <param name="maxSlides">Maximum number of slides to generate images for (null = all)</param>
        /// <param name="quality">Generation quality: draft, standard, high</param>
        /// <param name="aspectRatio">Image aspect ratio: 1:1, 16:9, 9:16, 4:3, 3:4, 21:9</param>
        /// <returns>Dictionary mapping slide index to generated image path</returns>
        public async Task<Dictionary<string, string>> GenerateImagesForPresentationAsync(
            int presentationId,
            int? maxSlides = null,
            string quality = "standard",
            string aspectRatio = "16:9")
        {
            try
            {
                _logger.LogInformation($"🎨 Starting image generation for presentation {presentationId}");

                // Fetch presentation with slides
                var presentation = await _context.Presentations
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.Id == presentationId);

                if (presentation == null)
                {
                    _logger.LogError($"❌ Presentation not found: {presentationId}");
                    return new Dictionary<string, string>();
                }

                // Build presentation data for Python script
                var presentationData = new
                {
                    id = presentation.Id,
                    title = presentation.Title,
                    topic = presentation.Topic,
                    slides = BuildSlideList(presentation)
                };

                // Write temporary JSON file
                string tempJsonPath = Path.Combine(
                    Path.GetTempPath(),
                    $"presentation_{presentationId}_{Guid.NewGuid().ToString().Substring(0, 8)}.json"
                );

                await File.WriteAllTextAsync(
                    tempJsonPath,
                    JsonSerializer.Serialize(presentationData, new JsonSerializerOptions { WriteIndented = true })
                );

                _logger.LogInformation($"📝 Presentation data written to: {tempJsonPath}");

                // Build Python script command
                var scriptPath = Path.Combine(_pythonScriptsPath, "generate_presentation_images.py");
                var resultsJsonPath = Path.Combine(
                    Path.GetTempPath(),
                    $"image_generation_results_{presentationId}_{Guid.NewGuid().ToString().Substring(0, 8)}.json"
                );

                var args = new List<string>
                {
                    "--json", tempJsonPath,
                    "--quality", quality,
                    "--aspect-ratio", aspectRatio,
                    "--output-json", resultsJsonPath
                };

                if (maxSlides.HasValue)
                {
                    args.AddRange(new[] { "--max-slides", maxSlides.Value.ToString() });
                }

                _logger.LogInformation($"🚀 Executing image generation script with quality={quality}, aspect-ratio={aspectRatio}");

                // Run Python script
                var result = await _pythonRunner.RunScriptAsync(
                    scriptPath,
                    string.Join(" ", args),
                    timeoutMs: 600000 // 10 minutes for multiple slides
                );

                _logger.LogInformation($"📊 Script output: {result}");

                // Read results
                var generatedImages = new Dictionary<string, string>();
                if (File.Exists(resultsJsonPath))
                {
                    try
                    {
                        var resultsJson = await File.ReadAllTextAsync(resultsJsonPath);
                        var resultsData = JsonSerializer.Deserialize<JsonElement>(resultsJson);

                        if (resultsData.TryGetProperty("generated_images", out var imagesElement))
                        {
                            var images = JsonSerializer.Deserialize<Dictionary<string, object>>(
                                imagesElement.GetRawText()
                            );

                            foreach (var kvp in images ?? new Dictionary<string, object>())
                            {
                                 var valStr = kvp.Value?.ToString();
                                 if (!string.IsNullOrEmpty(valStr))
                                 {
                                     generatedImages[kvp.Key] = valStr;
                                     _logger.LogInformation($"✅ Slide {kvp.Key}: {valStr}");
                                 }
                            }
                        }

                        // Log summary
                        if (resultsData.TryGetProperty("successful_count", out var successCount))
                        {
                            _logger.LogInformation($"🎉 Successfully generated {successCount} images");
                        }

                        // Cleanup
                        try { File.Delete(resultsJsonPath); }
                        catch { /* Ignore cleanup errors */ }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning($"⚠️ Failed to parse results JSON: {ex.Message}");
                    }
                }

                // Cleanup input file
                try { File.Delete(tempJsonPath); }
                catch { /* Ignore cleanup errors */ }

                _logger.LogInformation($"✨ Image generation completed: {generatedImages.Count} images generated");
                return generatedImages;
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error generating presentation images: {ex.Message}\n{ex.StackTrace}");
                return new Dictionary<string, string>();
            }
        }

        /// <summary>
        /// Generate image for a specific slide
        /// </summary>
        public async Task<string?> GenerateImageForSlideAsync(
            int presentationId,
            int slideIndex,
            string quality = "standard",
            string aspectRatio = "16:9")
        {
            try
            {
                _logger.LogInformation($"🎨 Generating image for presentation {presentationId}, slide {slideIndex}");

                var presentation = await _context.Presentations
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.Id == presentationId);

                if (presentation == null)
                {
                    _logger.LogError($"❌ Presentation not found: {presentationId}");
                    return null;
                }

                // Extract specific slide
                var presentationData = new
                {
                    id = presentation.Id,
                    title = presentation.Title,
                    topic = presentation.Topic,
                    slides = BuildSlideList(presentation).Skip(slideIndex).Take(1).ToList()
                };

                if (presentationData.slides.Count == 0)
                {
                    _logger.LogError($"❌ Slide {slideIndex} not found");
                    return null;
                }

                // Write temporary JSON
                string tempJsonPath = Path.Combine(
                    Path.GetTempPath(),
                    $"presentation_{presentationId}_slide{slideIndex}_{Guid.NewGuid().ToString().Substring(0, 8)}.json"
                );

                await File.WriteAllTextAsync(
                    tempJsonPath,
                    JsonSerializer.Serialize(presentationData, new JsonSerializerOptions { WriteIndented = true })
                );

                // Execute generation
                var scriptPath = Path.Combine(_pythonScriptsPath, "generate_presentation_images.py");
                var resultsJsonPath = Path.Combine(
                    Path.GetTempPath(),
                    $"image_generation_results_{presentationId}_{slideIndex}_{Guid.NewGuid().ToString().Substring(0, 8)}.json"
                );

                var args = new List<string>
                {
                    "--json", tempJsonPath,
                    "--max-slides", "1",
                    "--quality", quality,
                    "--aspect-ratio", aspectRatio,
                    "--output-json", resultsJsonPath
                };

                var result = await _pythonRunner.RunScriptAsync(
                    scriptPath,
                    string.Join(" ", args),
                    timeoutMs: 300000 // 5 minutes
                );

                _logger.LogInformation($"📊 Generation result: {result}");

                // Extract image path
                string? imagePath = null;
                if (File.Exists(resultsJsonPath))
                {
                    try
                    {
                        var resultsJson = await File.ReadAllTextAsync(resultsJsonPath);
                        var resultsData = JsonSerializer.Deserialize<JsonElement>(resultsJson);

                        if (resultsData.TryGetProperty("generated_images", out var imagesElement))
                        {
                            var images = JsonSerializer.Deserialize<Dictionary<string, object>>(
                                imagesElement.GetRawText()
                            );

                            var firstImg = images?.ContainsKey("0") == true ? images["0"]?.ToString() : null;
                            if (!string.IsNullOrEmpty(firstImg))
                            {
                                imagePath = firstImg;
                                _logger.LogInformation($"✅ Image generated: {imagePath}");
                            }
                        }

                        try { File.Delete(resultsJsonPath); }
                        catch { /* Ignore */ }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning($"⚠️ Failed to parse results: {ex.Message}");
                    }
                }

                // Cleanup
                try { File.Delete(tempJsonPath); }
                catch { /* Ignore */ }

                return imagePath;
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error generating slide image: {ex.Message}\n{ex.StackTrace}");
                return null;
            }
        }

        /// <summary>
        /// Build slide list from presentation content
        /// Extracts title and content for each slide
        /// </summary>
        private List<object> BuildSlideList(Presentation presentation)
        {
            var slides = new List<object>();

            if (string.IsNullOrEmpty(presentation.SlidesJson))
            {
                return slides;
            }

            try
            {
                var jsonDoc = JsonSerializer.Deserialize<JsonElement>(presentation.SlidesJson);

                if (jsonDoc.TryGetProperty("slides", out var slidesArray))
                {
                    foreach (var slideElement in slidesArray.EnumerateArray())
                    {
                        var slide = new
                        {
                            title = slideElement.TryGetProperty("title", out var titleProp)
                                ? titleProp.GetString() ?? ""
                                : "",
                            content = slideElement.TryGetProperty("content", out var contentProp)
                                ? contentProp.GetString() ?? ""
                                : ""
                        };

                        slides.Add(slide);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"⚠️ Failed to parse presentation JSON: {ex.Message}");
            }

            return slides;
        }

        /// <summary>
        /// Check if image generation is available (all dependencies installed)
        /// </summary>
        public async Task<bool> IsAvailableAsync()
        {
            try
            {
                var scriptPath = Path.Combine(_pythonScriptsPath, "generate_presentation_images.py");
                if (!File.Exists(scriptPath))
                {
                    _logger.LogWarning("⚠️ generate_presentation_images.py not found");
                    return false;
                }

                // Try to run verification
                var result = await _pythonRunner.RunScriptAsync(
                    scriptPath,
                    "--help",
                    timeoutMs: 10000
                );

                return !string.IsNullOrEmpty(result);
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"⚠️ Image generation service check failed: {ex.Message}");
                return false;
            }
        }
    }
}
