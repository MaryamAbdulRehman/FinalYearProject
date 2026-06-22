using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using FYPProject.Models;
using FYPProject.Data;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using DrawingColor = System.Drawing.Color;
using DrawingFont = System.Drawing.Font;
using DrawingImageFormat = System.Drawing.Imaging.ImageFormat;

#pragma warning disable CA1416 // Windows-only APIs

namespace FYPProject.Services
{
    public interface IExportService
    {
        Task<byte[]> ExportToPptx(string presentationId);
        Task<byte[]> ExportToPdf(string presentationId, bool includeNotes = false);
        Task<byte[]> ExportImages(string presentationId, ImageExportOptions options);
        Task<byte[]> ExportSlideAsImage(string presentationId, int slideIndex, ImageExportOptions options);
    }

    public class ExportService : IExportService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<ExportService> _logger;
        private readonly IPptGenerationService _pptService;

        public ExportService(
            ApplicationDbContext context,
            IConfiguration configuration,
            IWebHostEnvironment environment,
            ILogger<ExportService> logger,
            IPptGenerationService pptService)
        {
            _context = context;
            _configuration = configuration;
            _environment = environment;
            _logger = logger;
            _pptService = pptService;
        }

        public async Task<byte[]> ExportToPptx(string presentationId)
        {
            try
            {
                var presentation = await _context.Presentations.FindAsync(int.Parse(presentationId));
                if (presentation == null) throw new Exception("Presentation not found");

                return await _pptService.GeneratePptBytesAsync(presentation.SlidesJson, presentation.Title);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting to PPTX for presentation {Id}", presentationId);
                throw;
            }
        }

        public async Task<byte[]> ExportToPdf(string presentationId, bool includeNotes = false)
        {
            try
            {
                var presentation = await _context.Presentations.FindAsync(int.Parse(presentationId));
                if (presentation == null) throw new Exception("Presentation not found");

                var options = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var slides = System.Text.Json.JsonSerializer.Deserialize<List<SlideData>>(presentation.SlidesJson, options) ?? new();

                QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
                
                var document = QuestPDF.Fluent.Document.Create(container =>
                {
                    foreach (var slide in slides)
                    {
                        container.Page(page =>
                        {
                            page.Size(QuestPDF.Helpers.PageSizes.A4.Landscape());
                            page.Margin(1, QuestPDF.Infrastructure.Unit.Centimetre);
                            page.PageColor(QuestPDF.Helpers.Colors.White);
                            
                            page.Header().Text(presentation.Title)
                                .SemiBold().FontSize(20).FontColor(QuestPDF.Helpers.Colors.Blue.Medium);
                            
                            page.Content().PaddingVertical(10).Column(slideColumn =>
                            {
                                slideColumn.Item().Text(slide.title).Bold().FontSize(16);
                                
                                if (!string.IsNullOrEmpty(slide.imageUrl))
                                {
                                    var cleanUrl = slide.imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
                                    var imgPath = Path.Combine(_environment.WebRootPath, cleanUrl);
                                    if (File.Exists(imgPath))
                                    {
                                        slideColumn.Item().Image(imgPath);
                                    }
                                }
                                
                                foreach (var point in slide.bulletPoints)
                                {
                                    slideColumn.Item().Text("• " + point).FontSize(12);
                                }
                            });
                            
                            page.Footer().AlignCenter().Text(x =>
                            {
                                x.Span("Page ");
                                x.CurrentPageNumber();
                            });
                        });
                    }
                });

                return document.GeneratePdf();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting to PDF for presentation {Id}", presentationId);
                throw;
            }
        }

        private class SlideData
        {
            public string title { get; set; } = "";
            public List<string> bulletPoints { get; set; } = new();
            public string imageUrl { get; set; } = "";
        }


        public async Task<byte[]> ExportImages(string presentationId, ImageExportOptions options)
        {
            try
            {
                // Create ZIP with slide images
                using (var memoryStream = new MemoryStream())
                {
                    using (var zipArchive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                    {
                        // Create sample slides for demonstration
                        for (int i = 1; i <= 3; i++)
                        {
                            var slideImage = await CreateSlideImage($"Sample Slide {i}", i, options);
                            
                            var (width, height) = GetImageDimensions(options);
                            var entryName = $"Slide_{i}_Sample.{options.Format.ToLower()}";
                            var zipEntry = zipArchive.CreateEntry(entryName);
                            
                            using (var entryStream = zipEntry.Open())
                            using (var imageStream = new MemoryStream(slideImage))
                            {
                                await imageStream.CopyToAsync(entryStream);
                            }
                        }
                    }
                    
                    return memoryStream.ToArray();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting images for presentation {Id}", presentationId);
                throw;
            }
        }

        public async Task<byte[]> ExportSlideAsImage(string presentationId, int slideIndex, ImageExportOptions options)
        {
            try
            {
                return await CreateSlideImage($"Slide {slideIndex}", slideIndex, options);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting slide {SlideNumber} from presentation {Id}", slideIndex, presentationId);
                throw;
            }
        }

        private (int Width, int Height) GetImageDimensions(ImageExportOptions options)
        {
            if (options.Size == "Custom" && options.CustomWidth.HasValue && options.CustomHeight.HasValue)
            {
                return (options.CustomWidth.Value, options.CustomHeight.Value);
            }

            var preset = ImageSizePreset.GetPresets().FirstOrDefault(p => p.Name == options.Size);
            return preset != null ? (preset.Width, preset.Height) : (1280, 720);
        }

        private async Task<byte[]> CreateSlideImage(string title, int slideNumber, ImageExportOptions options)
        {
            try
            {
                var (width, height) = GetImageDimensions(options);

                using (var bitmap = new global::System.Drawing.Bitmap(width, height))
                using (var graphics = global::System.Drawing.Graphics.FromImage(bitmap))
                {
                    // Set background to MIND2DECK color
                    graphics.Clear(global::System.Drawing.Color.FromArgb(15, 15, 26)); // #0f0f1a

                    // Draw slide title
                    var titleFont = new global::System.Drawing.Font("Poppins", 32, global::System.Drawing.FontStyle.Bold);
                    var titleBrush = new global::System.Drawing.SolidBrush(global::System.Drawing.Color.FromArgb(0, 217, 255)); // #00D9FF
                    graphics.DrawString(title, titleFont, titleBrush, new global::System.Drawing.PointF(50, 50));

                    // Draw slide content
                    var contentFont = new global::System.Drawing.Font("Poppins", 16, global::System.Drawing.FontStyle.Regular);
                    var contentBrush = new global::System.Drawing.SolidBrush(global::System.Drawing.Color.FromArgb(176, 176, 192)); // #b0b0c0
                    var contentText = $"Slide {slideNumber}\nContent generated by PresentAI";
                    graphics.DrawString(contentText, contentFont, contentBrush, 
                        new global::System.Drawing.RectangleF(50, 150, width - 100, height - 250));

                    // Add watermark if enabled
                    if (options.IncludeWatermark)
                    {
                        var watermarkFont = new global::System.Drawing.Font("Poppins", 12, global::System.Drawing.FontStyle.Italic);
                        var watermarkBrush = new global::System.Drawing.SolidBrush(global::System.Drawing.Color.FromArgb(128, 157, 78, 221)); // Semi-transparent purple
                        graphics.DrawString("Created with PresentAI by MIND2DECK", watermarkFont, 
                            watermarkBrush, new global::System.Drawing.PointF(width - 350, height - 50));
                    }

                    // Draw border
                    var borderPen = new global::System.Drawing.Pen(global::System.Drawing.Color.FromArgb(157, 78, 221), 2); // #9D4EDD
                    graphics.DrawRectangle(borderPen, 0, 0, width - 1, height - 1);

                    // Save to memory stream
                    using (var memoryStream = new MemoryStream())
                    {
                        DrawingImageFormat format = GetImageFormat(options.Format);
                        
                        if (format == DrawingImageFormat.Jpeg)
                        {
                            var encoderParams = new global::System.Drawing.Imaging.EncoderParameters(1);
                            encoderParams.Param[0] = new global::System.Drawing.Imaging.EncoderParameter(global::System.Drawing.Imaging.Encoder.Quality, (long)options.Quality);
                            var jpegEncoder = global::System.Drawing.Imaging.ImageCodecInfo.GetImageEncoders()
                                .First(e => e.FormatID == DrawingImageFormat.Jpeg.Guid);
                            bitmap.Save(memoryStream, jpegEncoder, encoderParams);
                        }
                        else
                        {
                            bitmap.Save(memoryStream, format);
                        }
                        
                        return await Task.FromResult(memoryStream.ToArray());
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating slide image for slide {SlideNumber}", slideNumber);
                throw;
            }
        }

        private DrawingImageFormat GetImageFormat(string format)
        {
            return format.ToUpper() switch
            {
                "JPG" => DrawingImageFormat.Jpeg,
                "JPEG" => DrawingImageFormat.Jpeg,
                "PNG" => DrawingImageFormat.Png,
                "BMP" => DrawingImageFormat.Bmp,
                "GIF" => DrawingImageFormat.Gif,
                "TIFF" => DrawingImageFormat.Tiff,
                _ => DrawingImageFormat.Png
            };
        }
    }
}
