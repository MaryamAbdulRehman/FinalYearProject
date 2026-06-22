using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using P = DocumentFormat.OpenXml.Presentation;
using A = DocumentFormat.OpenXml.Drawing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;

namespace FYPProject.Services
{
    public class PptGenerationService : IPptGenerationService
    {
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<PptGenerationService> _logger;
        private readonly string _folder = "Presentations";

        public PptGenerationService(IWebHostEnvironment env, ILogger<PptGenerationService> logger)
        {
            _env = env;
            _logger = logger;
            // Ensure directory exists in wwwroot
            var presentationsPath = Path.Combine(_env.WebRootPath, _folder);
            if (!Directory.Exists(presentationsPath))
            {
                Directory.CreateDirectory(presentationsPath);
            }
        }

        public Task<byte[]> GeneratePptBytesAsync(string slidesJson, string title)
        {
            _logger.LogInformation("[PPT] Generating robust PPTX file for better compatibility.");
            
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var slides = JsonSerializer.Deserialize<SlideData[]>(slidesJson, options) ?? Array.Empty<SlideData>();
            
            using var stream = new MemoryStream();
            using (var presentationDocument = PresentationDocument.Create(stream, PresentationDocumentType.Presentation))
            {
                var presentationPart = presentationDocument.AddPresentationPart();
                // Setup Parts First
                var slideMasterPart = presentationPart.AddNewPart<SlideMasterPart>();
                slideMasterPart.SlideMaster = CreateSlideMaster();

                var slideLayoutPart = slideMasterPart.AddNewPart<SlideLayoutPart>();
                slideLayoutPart.SlideLayout = CreateSlideLayout();

                slideMasterPart.SlideMaster.SlideLayoutIdList = new P.SlideLayoutIdList(
                    new P.SlideMasterId { Id = 2147483648U, RelationshipId = slideMasterPart.GetIdOfPart(slideLayoutPart) }
                );

                var themePart = slideMasterPart.AddNewPart<ThemePart>();
                themePart.Theme = CreateTheme();
                themePart.Theme.Save();
                slideMasterPart.SlideMaster.Save();

                var presPropsPart = presentationPart.AddNewPart<PresentationPropertiesPart>();
                presPropsPart.PresentationProperties = new P.PresentationProperties();
                presPropsPart.PresentationProperties.Save();

                var viewPropsPart = presentationPart.AddNewPart<ViewPropertiesPart>();
                viewPropsPart.ViewProperties = new P.ViewProperties();
                viewPropsPart.ViewProperties.Save();

                var corePropsPart = presentationDocument.AddCoreFilePropertiesPart();
                corePropsPart.CoreFileProperties.Title = title;
                corePropsPart.CoreFileProperties.Creator = "Mind2Deck AI";
                corePropsPart.CoreFileProperties.Revision = "1";
                corePropsPart.CoreFileProperties.Created = DateTime.Now;

                var extendedPropsPart = presentationDocument.AddExtendedFilePropertiesPart();
                extendedPropsPart.Properties = new DocumentFormat.OpenXml.ExtendedProperties.Properties(
                    new DocumentFormat.OpenXml.ExtendedProperties.Application("Mind2Deck AI Generator"),
                    new DocumentFormat.OpenXml.ExtendedProperties.TotalTime("1"),
                    new DocumentFormat.OpenXml.ExtendedProperties.Template("Normal")
                );

                // Initialize Presentation and Append Children in MANDATORY ORDER
                presentationPart.Presentation = new P.Presentation();
                
                // 1. SlideMasterIdList
                presentationPart.Presentation.Append(new P.SlideMasterIdList(
                    new P.SlideMasterId { Id = 2147483648U, RelationshipId = presentationPart.GetIdOfPart(slideMasterPart) }
                ));

                // 2. SlideIdList
                var slideIdList = new P.SlideIdList();
                uint slideIdCounter = 256;
                int slideIndex = 1;

                foreach (var slideData in slides)
                {
                    var slidePart = presentationPart.AddNewPart<SlidePart>();
                    slidePart.Slide = CreateSlide(slideData, slideIdCounter, slideIndex);
                    slidePart.AddPart(slideLayoutPart);

                    slideIdList.Append(new P.SlideId { 
                        Id = slideIdCounter++, 
                        RelationshipId = presentationPart.GetIdOfPart(slidePart) 
                    });

                    if (!string.IsNullOrEmpty(slideData.ImageUrl))
                    {
                        AddImageToSlide(slidePart, slideData.ImageUrl, slideIdCounter);
                    }
                    slideIndex++;
                }
                presentationPart.Presentation.Append(slideIdList);
                
                // 3. SlideSize
                presentationPart.Presentation.Append(new P.SlideSize { Cx = 12192000, Cy = 6858000, Type = P.SlideSizeValues.Screen16x9 });
                
                // 4. NotesSize
                presentationPart.Presentation.Append(new P.NotesSize { Cx = 6858000, Cy = 9144000 });
                
                presentationPart.Presentation.Save();
                presentationDocument.Save();
            }

            return Task.FromResult(stream.ToArray());
        }

        private P.SlideMaster CreateSlideMaster()
        {
            return new P.SlideMaster(
                new P.CommonSlideData(new P.ShapeTree(
                    new P.NonVisualGroupShapeProperties(
                        new P.NonVisualDrawingProperties { Id = 1U, Name = "" },
                        new P.NonVisualGroupShapeDrawingProperties(),
                        new P.ApplicationNonVisualDrawingProperties()
                    ),
                    new P.GroupShapeProperties(new A.TransformGroup())
                )),
                new P.ColorMap { Background1 = A.ColorSchemeIndexValues.Light1, Text1 = A.ColorSchemeIndexValues.Dark1, Background2 = A.ColorSchemeIndexValues.Light2, Text2 = A.ColorSchemeIndexValues.Dark2, Accent1 = A.ColorSchemeIndexValues.Accent1, Accent2 = A.ColorSchemeIndexValues.Accent2, Accent3 = A.ColorSchemeIndexValues.Accent3, Accent4 = A.ColorSchemeIndexValues.Accent4, Accent5 = A.ColorSchemeIndexValues.Accent5, Accent6 = A.ColorSchemeIndexValues.Accent6, Hyperlink = A.ColorSchemeIndexValues.Hyperlink, FollowedHyperlink = A.ColorSchemeIndexValues.FollowedHyperlink }
            );
        }

        private P.SlideLayout CreateSlideLayout()
        {
            return new P.SlideLayout(
                new P.CommonSlideData(new P.ShapeTree(
                    new P.NonVisualGroupShapeProperties(
                        new P.NonVisualDrawingProperties { Id = 1U, Name = "" },
                        new P.NonVisualGroupShapeDrawingProperties(),
                        new P.ApplicationNonVisualDrawingProperties()
                    ),
                    new P.GroupShapeProperties(new A.TransformGroup())
                ))
            );
        }

        private P.Slide CreateSlide(SlideData data, uint id, int index)
        {
            var shapeTree = new P.ShapeTree(
                new P.NonVisualGroupShapeProperties(
                    new P.NonVisualDrawingProperties { Id = 1U, Name = "" },
                    new P.NonVisualGroupShapeDrawingProperties(),
                    new P.ApplicationNonVisualDrawingProperties()
                ),
                new P.GroupShapeProperties(new A.TransformGroup())
            );

            // Title Shape
            shapeTree.Append(CreateTextShape(data.Title ?? "Slide", 457200L, 457200L, 11277600L, 914400L, 3600, true, id * 10 + 1));

            // Collect all bullet points
            var items = new List<string>();
            if (!string.IsNullOrEmpty(data.Content)) items.Add(data.Content);
            if (data.BulletPoints != null) items.AddRange(data.BulletPoints);

            // Simple Text / Paragraph Mode (Removed Styled Boxes for compatibility and user preference)
            var contentBuilder = new System.Text.StringBuilder();
            foreach (var item in items)
            {
                if (contentBuilder.Length > 0) contentBuilder.Append("\n\n");
                contentBuilder.Append("• ");
                contentBuilder.Append(item);
            }

            long contentWidth = string.IsNullOrEmpty(data.ImageUrl) ? 11277600L : 6000000L;
            shapeTree.Append(CreateTextShape(contentBuilder.ToString(), 457200L, 1524000L, contentWidth, 4572000L, 2000, false, id * 10 + 2));

            return new P.Slide(
                new P.CommonSlideData(shapeTree),
                new P.ColorMapOverride(new A.MasterColorMapping())
            );
        }

        private A.Theme CreateTheme()
        {
            return new A.Theme(
                new A.ThemeElements(
                    new A.ColorScheme(
                        new A.Dark1Color(new A.SystemColor { Val = A.SystemColorValues.WindowText, LastColor = "000000" }),
                        new A.Light1Color(new A.SystemColor { Val = A.SystemColorValues.Window, LastColor = "FFFFFF" }),
                        new A.Dark2Color(new A.RgbColorModelHex { Val = "1F4E78" }),
                        new A.Light2Color(new A.RgbColorModelHex { Val = "E7E6E6" }),
                        new A.Accent1Color(new A.RgbColorModelHex { Val = "4472C4" }),
                        new A.Accent2Color(new A.RgbColorModelHex { Val = "ED7D31" }),
                        new A.Accent3Color(new A.RgbColorModelHex { Val = "A5A5A5" }),
                        new A.Accent4Color(new A.RgbColorModelHex { Val = "FFC000" }),
                        new A.Accent5Color(new A.RgbColorModelHex { Val = "5B9BD5" }),
                        new A.Accent6Color(new A.RgbColorModelHex { Val = "70AD47" }),
                        new A.Hyperlink(new A.RgbColorModelHex { Val = "0563C1" }),
                        new A.FollowedHyperlinkColor(new A.RgbColorModelHex { Val = "954F72" })
                    ) { Name = "Office" },
                    new A.FontScheme(
                        new A.MajorFont(new A.LatinFont { Typeface = "Calibri Light" }, new A.EastAsianFont { Typeface = "" }, new A.ComplexScriptFont { Typeface = "" }),
                        new A.MinorFont(new A.LatinFont { Typeface = "Calibri" }, new A.EastAsianFont { Typeface = "" }, new A.ComplexScriptFont { Typeface = "" })
                    ) { Name = "Office" },
                    new A.FormatScheme(
                        new A.FillStyleList(new A.SolidFill(new A.SchemeColor { Val = A.SchemeColorValues.Accent1 })),
                        new A.LineStyleList(new A.Outline(new A.SolidFill(new A.SchemeColor { Val = A.SchemeColorValues.Accent1 }))),
                        new A.EffectStyleList(new A.EffectStyle(new A.EffectList())),
                        new A.BackgroundFillStyleList(new A.SolidFill(new A.SchemeColor { Val = A.SchemeColorValues.Light1 }))
                    ) { Name = "Office" }
                )
            ) { Name = "Office Theme" };
        }

        private P.Shape CreateTextShape(string text, long x, long y, long cx, long cy, int fontSize, bool isBold, uint id)
        {
            var textBody = new P.TextBody(
                new A.BodyProperties(),
                new A.ListStyle()
            );

            var lines = text.Split('\n');
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                textBody.Append(new A.Paragraph(
                    new A.Run(
                        new A.RunProperties { FontSize = fontSize, Bold = isBold },
                        new A.Text(line)
                    )
                ));
            }

            return new P.Shape(
                new P.NonVisualShapeProperties(
                    new P.NonVisualDrawingProperties { Id = id, Name = "Text Box" },
                    new P.NonVisualShapeDrawingProperties(new A.ShapeLocks { NoGrouping = true }),
                    new P.ApplicationNonVisualDrawingProperties()
                ),
                new P.ShapeProperties(
                    new A.Transform2D(
                        new A.Offset { X = x, Y = y },
                        new A.Extents { Cx = cx, Cy = cy }
                    ),
                    new A.PresetGeometry { Preset = A.ShapeTypeValues.Rectangle }
                ),
                textBody
            );
        }

        private void AddImageToSlide(SlidePart slidePart, string imageUrl, uint id)
        {
            try
            {
                var cleanUrl = imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
                var imagePath = Path.Combine(_env.WebRootPath, cleanUrl);

                if (!File.Exists(imagePath)) return;

                var imagePart = slidePart.AddImagePart(ImagePartType.Png);
                using (var stream = File.OpenRead(imagePath))
                {
                    imagePart.FeedData(stream);
                }

                if (slidePart.Slide?.CommonSlideData?.ShapeTree == null) return;
                var shapeTree = slidePart.Slide.CommonSlideData.ShapeTree;

                // Adjust positioning: If it's a styled slide or has lots of text, put image in a specific spot.
                // Otherwise, center it or put it on the right.
                // 16:9 Width is 12192000. Center is 6096000.
                
                long imgWidth = 5000000L;
                long imgHeight = 3750000L;
                long imgX = 6500000L; // Right side
                long imgY = 1500000L;

                shapeTree.Append(new P.Picture(
                    new P.NonVisualPictureProperties(
                        new P.NonVisualDrawingProperties { Id = id * 10 + 3, Name = "Slide Image" },
                        new P.NonVisualPictureDrawingProperties(),
                        new P.ApplicationNonVisualDrawingProperties()
                    ),
                    new P.BlipFill(
                        new A.Blip { Embed = slidePart.GetIdOfPart(imagePart) },
                        new A.Stretch(new A.FillRectangle())
                    ),
                    new P.ShapeProperties(
                        new A.Transform2D(
                            new A.Offset { X = imgX, Y = imgY },
                            new A.Extents { Cx = imgWidth, Cy = imgHeight }
                        ),
                        new A.PresetGeometry { Preset = A.ShapeTypeValues.Rectangle }
                    )
                ));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding image to slide");
            }
        }

        public async Task<string> SavePptToFileAsync(byte[] pptBytes, string fileName)
        {
            var path = Path.Combine(_env.WebRootPath, _folder, fileName);
            await File.WriteAllBytesAsync(path, pptBytes);
            return $"/{_folder}/{fileName}";
        }

        private class SlideData 
        { 
            public string Title { get; set; } = ""; 
            public string Content { get; set; } = ""; 
            public string ImageUrl { get; set; } = "";
            public string[]? BulletPoints { get; set; }
        }
    }
}