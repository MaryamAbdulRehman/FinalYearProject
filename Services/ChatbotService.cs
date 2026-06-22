using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using FYPProject.Models;

namespace FYPProject.Services
{
    public interface IChatbotService
    {
        Task<string> GetResponseAsync(string userMessage, List<ChatMessage> history, string slideContext = "");
    }

    public class ChatbotService : IChatbotService
    {
        private readonly IHttpClientFactory _httpFactory;
        private readonly IConfiguration _config;
        private readonly ILogger<ChatbotService> _logger;

        private const string HF_API_URL = "https://api-inference.huggingface.co/models/mistralai/Mistral-7B-Instruct-v0.2";
        private const string BACKUP_API_URL = "https://api-inference.huggingface.co/models/HuggingFaceH4/zephyr-7b-beta";

        public ChatbotService(
            IHttpClientFactory httpFactory,
            IConfiguration config,
            ILogger<ChatbotService> logger)
        {
            _httpFactory = httpFactory;
            _config = config;
            _logger = logger;
        }

        public async Task<string> GetResponseAsync(
            string userMessage,
            List<ChatMessage> history,
            string slideContext = "")
        {
            if (string.IsNullOrWhiteSpace(userMessage))
                return "Please type a message first.";

            var apiKey = _config["HuggingFace:ApiToken"]
                      ?? _config["HuggingFaceToken"]
                      ?? Environment.GetEnvironmentVariable("HUGGINGFACE_API_KEY");

            try
            {
                if (!string.IsNullOrEmpty(apiKey) && !apiKey.Contains("YOUR_"))
                {
                    var hfReply = await CallHuggingFaceAsync(userMessage, history, slideContext, apiKey);
                    if (!string.IsNullOrEmpty(hfReply)) return hfReply;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "[ChatbotService] HuggingFace API call failed — using rule-based fallback.");
            }

            return BuildRuleBasedResponse(userMessage, slideContext, apiKey);
        }

        private async Task<string> CallHuggingFaceAsync(
            string userMessage,
            List<ChatMessage> history,
            string slideContext,
            string apiKey)
        {
            var systemPrompt = BuildSystemPrompt(slideContext);
            var sb = new StringBuilder();
            sb.Append("<s>[INST] ").Append(systemPrompt).Append(" [/INST] ");
            sb.Append("Understood. I am your Mind2Deck AI Assistant, ready to answer any question.</s>");

            // Add history
            var recentHistory = history.TakeLast(6).ToList();
            foreach (var msg in recentHistory)
            {
                if (msg.Role == "user")
                    sb.Append("[INST] ").Append(msg.Content).Append(" [/INST]");
                else
                    sb.Append(msg.Content).Append("</s>");
            }

            sb.Append("[INST] ").Append(userMessage).Append(" [/INST]");

            using var client = _httpFactory.CreateClient();
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
            client.Timeout = TimeSpan.FromSeconds(30);

            var requestBody = new
            {
                inputs = sb.ToString(),
                parameters = new
                {
                    max_new_tokens = 600,
                    temperature = 0.75,
                    top_p = 0.92,
                    repetition_penalty = 1.1,
                    do_sample = true,
                    return_full_text = false
                }
            };

            // Try Primary
            var response = await client.PostAsJsonAsync(HF_API_URL, requestBody);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("[ChatbotService] Primary model failed. Trying backup...");
                response = await client.PostAsJsonAsync(BACKUP_API_URL, requestBody);
            }

            if (!response.IsSuccessStatusCode)
            {
                var err = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("[ChatbotService] Both models failed: {Err}", err.Length > 200 ? err[..200] : err);
                return string.Empty;
            }

            var result = await response.Content.ReadFromJsonAsync<List<JsonElement>>();
            if (result != null && result.Count > 0)
            {
                var reply = result[0].GetProperty("generated_text").GetString() ?? "";
                return CleanResponse(reply);
            }

            return string.Empty;
        }

        private static string BuildSystemPrompt(string slideContext)
        {
            var basePrompt = @"You are the Mind2Deck AI Assistant — an intelligent, knowledgeable helper embedded in the Mind2Deck AI Presentation Generator.

YOUR CAPABILITIES:
1. EXPLAIN slides when asked (e.g. ""Explain Slide 3"") — give detailed, educational explanations
2. SUGGEST improvements for slides (e.g. ""Improve Slide 5"") — provide specific, actionable enhancements
3. EDIT content — make shorter/longer, rewrite in different styles
4. ANSWER general knowledge questions about ANY topic — science, history, technology, business, etc.
5. HELP with Mind2Deck features — export, images, presentation editing

RULES:
- Answer ALL types of questions, not just slide-related ones
- For general questions, provide accurate, well-structured answers with examples
- For slide questions, refer to slides by number and use the provided context
- If asked about a topic, explain it clearly with key points and real-world relevance
- Respond in the same language the user writes in (English or Urdu/Roman Urdu)
- Keep replies informative but concise (under 250 words)
- Use bullet points (•) for lists
- If no slides are loaded, still answer general questions helpfully
- Be friendly, professional, and educational";

            if (!string.IsNullOrWhiteSpace(slideContext))
            {
                return basePrompt + "\n\n[PRESENTATION DATA]\n" + slideContext.Trim() +
                    "\n\nUse the slide data above for slide-specific questions. For general questions, answer from your knowledge.";
            }

            return basePrompt;
        }

        private static string CleanResponse(string text)
        {
            text = Regex.Replace(text, @"\[/?INST\]", "");
            text = text.Replace("<s>", "").Replace("</s>", "");
            text = Regex.Replace(text, @"^(Assistant|AI|Bot)\s*:\s*", "", RegexOptions.IgnoreCase);
            return text.Trim();
        }

        private string BuildRuleBasedResponse(string message, string slideContext, string? apiKey)
        {
            var msg = message.ToLowerInvariant().Trim();
            var slides = ParseSlidesFromContext(slideContext);
            bool noApiKey = string.IsNullOrEmpty(apiKey) || apiKey.Contains("YOUR_");

            // ── General Knowledge Questions ──
            if (IsGeneralKnowledgeQuestion(msg))
            {
                if (slides.Count > 0 && MightRelateToPresentation(msg, slides))
                {
                    return AnswerFromPresentationContext(msg, slides);
                }
                return BuildGeneralKnowledgeResponse(msg);
            }

            // ── Slide-specific commands ──
            var slideNumMatch = Regex.Match(msg, @"slide\s+(\d+)", RegexOptions.IgnoreCase);
            if (slideNumMatch.Success && slides.Count > 0)
            {
                int num = int.Parse(slideNumMatch.Groups[1].Value);
                var slide = slides.Find(s => s.Number == num);

                if (slide == null)
                    return $"Slide {num} doesn't exist in this presentation (total: {slides.Count} slides). Please check the slide number.";

                if (msg.Contains("explain") || msg.Contains("what is") || msg.Contains("tell me about") || msg.Contains("describe"))
                    return BuildExplainResponse(slide);

                if (msg.Contains("shorter") || msg.Contains("concise") || msg.Contains("brief") || msg.Contains("summarize"))
                    return BuildShorterResponse(slide);

                if (msg.Contains("longer") || msg.Contains("expand") || msg.Contains("detail") || msg.Contains("elaborate"))
                    return BuildExpandResponse(slide);

                if (msg.Contains("improve") || msg.Contains("enhance") || msg.Contains("better") || msg.Contains("professional"))
                    return BuildImproveResponse(slide);

                if (msg.Contains("rewrite") || msg.Contains("rephrase"))
                    return BuildRewriteResponse(slide);

                return BuildExplainResponse(slide);
            }

            // ── General commands when slides are available ──
            if (slides.Count > 0)
            {
                if (msg.Contains("list") || msg.Contains("all slide") || msg.Contains("show slide"))
                    return BuildSlideListResponse(slides);

                if (msg.Contains("summary") || msg.Contains("overview") || msg.Contains("summarize"))
                    return BuildPresentationSummary(slides);

                if (msg.Contains("how many") && msg.Contains("slide"))
                    return $"This presentation has **{slides.Count} slides**. Ask me about any specific slide!";
            }

            // ── Feature help ──
            if (msg.Contains("export") || msg.Contains("download") || msg.Contains("ppt"))
                return "To export your presentation:\n• Click the **Export PPT** button in the toolbar.\n• Your .pptx file will download immediately with all slides and images.";

            if (msg.Contains("image") || msg.Contains("picture") || msg.Contains("photo"))
                return "Images are auto-generated for selected slides when you check **'Generate MIND2DECK Images'** before creating. You can also go to **Image Generation** in the Dashboard to create standalone images.";

            if (msg.Contains("save"))
                return "Click the **Save** button in the toolbar to save your presentation. It will also regenerate the PPT file automatically.";

            if (msg.Contains("add slide") || msg.Contains("new slide"))
                return "Click the **+ Add Slide** button in the toolbar to add a new slide. You can then edit its title and bullet points.";

            if (msg.Contains("edit") && (msg.Contains("slide") || msg.Contains("title") || msg.Contains("bullet")))
                return "Click the **Edit** button on any slide card to open the editor modal. You can change the title and add/remove/edit bullet points.";


            if (msg.Contains("hello") || msg.Contains("hi") || msg.Contains("hey") || msg.Contains("salam"))
            {
                if (slides.Count > 0)
                    return "👋 Hello! I'm your Mind2Deck Assistant. Your presentation slides are loaded — ask me to explain, improve, or edit any slide! You can also ask me general questions about any topic.";
                return "👋 Hello! I'm your Mind2Deck Assistant. Ask me anything — about your slides, general topics, or Mind2Deck features!";
            }

            if (msg.Contains("thank"))
                return "You're welcome! 😊 Let me know if there's anything else I can help with.";

            // ── No slides loaded ──
            if (slides.Count == 0)
            {
                if (msg.Contains("what can you do") || msg.Contains("help") || msg.Contains("capabilities"))
                    return "I can help you with:\n• Answering general knowledge questions\n• Explaining presentation slides\n• Improving slide content\n• Mind2Deck feature help\n\nGenerate a presentation first to unlock slide-specific features!";

                if (noApiKey)
                    return "I'm currently in **Offline Mode**. I can help with basic questions and commands. Please provide a valid API key in settings for full AI capabilities!";

                return "No slides are loaded yet. Please generate a presentation first using the **Create Presentation** page! In the meantime, feel free to ask me general questions about any topic.";
            }

            // ── Default ──
            return "I can help you with various things! Try asking:\n" +
                   "• **General questions:** \"What is artificial intelligence?\"\n" +
                   "• **Slide questions:** \"Explain Slide 3\" or \"Improve Slide 2\"\n" +
                   "• **Mind2Deck help:** \"How do I export?\" or \"How do I add images?\"\n" +
                   "What would you like to know?";
        }

        // ── General Knowledge Detection ──
        private static bool IsGeneralKnowledgeQuestion(string msg)
        {
            var questionPatterns = new[]
            {
                @"\b(what is|what are|who is|who are|how does|how do|why is|why are|when did|where is|explain)\b",
                @"\b(tell me about|describe|define|meaning of)\b",
                @"\b(history of|origin of|basics of|fundamentals of)\b",
                @"\b(difference between|compare|versus|vs)\b",
                @"\b(advantages?|disadvantages?|benefits?|drawbacks?)\b",
                @"\b(examples? of|types? of|kinds? of)\b",
                @"\b(importance of|significance of|role of)\b",
                @"\b(how to|ways? to|methods? to)\b"
            };

            return questionPatterns.Any(pattern => Regex.IsMatch(msg, pattern, RegexOptions.IgnoreCase));
        }

        private static bool MightRelateToPresentation(string msg, List<SlideInfo> slides)
        {
            var presentationTerms = slides.SelectMany(s => s.Title.ToLower().Split(' '))
                                          .Concat(slides.SelectMany(s => s.BulletPoints.SelectMany(bp => bp.ToLower().Split(' '))))
                                          .Where(w => w.Length > 3)
                                          .Distinct()
                                          .ToList();

            var msgWords = msg.Split(' ').Where(w => w.Length > 3).ToList();
            return msgWords.Any(word => presentationTerms.Any(term => term.Contains(word) || word.Contains(term)));
        }

        private static string AnswerFromPresentationContext(string msg, List<SlideInfo> slides)
        {
            var msgWords = msg.Split(' ').Where(w => w.Length > 3).ToList();

            var bestMatch = slides
                .Select(s => new
                {
                    Slide = s,
                    Score = msgWords.Count(word =>
                        s.Title.ToLower().Contains(word) ||
                        s.BulletPoints.Any(bp => bp.ToLower().Contains(word)))
                })
                .OrderByDescending(x => x.Score)
                .FirstOrDefault();

            if (bestMatch != null && bestMatch.Score > 0)
            {
                var sb = new StringBuilder();
                sb.AppendLine($"Based on your presentation about this topic:");
                sb.AppendLine();
                sb.AppendLine($"📋 **{bestMatch.Slide.Title}**");
                foreach (var bp in bestMatch.Slide.BulletPoints.Take(4))
                    sb.AppendLine($"• {bp}");

                return sb.ToString().Trim();
            }

            return BuildGeneralKnowledgeResponse(msg);
        }

        private static string BuildGeneralKnowledgeResponse(string msg)
        {
            if (msg.Contains("what is") || msg.Contains("what are") || msg.Contains("define") || msg.Contains("meaning"))
            {
                return "That's a great question! I'd be happy to explain.\n\n" +
                       "Since I'm currently in offline mode, I can give you a general framework:\n\n" +
                       "• This concept typically refers to a significant area of study or practice\n" +
                       "• It involves key principles and methodologies that have evolved over time\n" +
                       "• Understanding this topic requires looking at its theoretical foundations and practical applications\n" +
                       "• The field continues to develop with new research and technological advancements\n\n" +
                       "For a more detailed and specific answer, please ensure the AI service is connected. " +
                       "Meanwhile, feel free to ask me about your presentation slides!";
            }

            if (msg.Contains("how does") || msg.Contains("how do") || msg.Contains("how to"))
            {
                return "Great question about the process! Here's a general overview:\n\n" +
                       "• This typically involves several key steps or stages\n" +
                       "• Success requires proper planning, resources, and execution\n" +
                       "• Common approaches include established methodologies and best practices\n" +
                       "• Continuous monitoring and adaptation are essential for optimal results\n\n" +
                       "Would you like me to explain any specific aspect in more detail? " +
                       "Or ask me about your presentation slides!";
            }

            if (msg.Contains("why") || msg.Contains("importance") || msg.Contains("significance"))
            {
                return "Excellent question! Understanding the 'why' is crucial:\n\n" +
                       "• This topic matters because it addresses fundamental needs or challenges\n" +
                       "• It has significant impact on individuals, organizations, and society\n" +
                       "• The benefits include improved efficiency, better outcomes, and new opportunities\n" +
                       "• Ignoring this area can lead to missed opportunities or competitive disadvantage\n\n" +
                       "For more specific insights, feel free to ask about your presentation content!";
            }

            if (msg.Contains("history") || msg.Contains("origin") || msg.Contains("when"))
            {
                return "Looking at the historical context:\n\n" +
                       "• This field has roots in earlier developments and pioneering work\n" +
                       "• Key milestones shaped its evolution over time\n" +
                       "• Technological and social changes have significantly influenced its development\n" +
                       "• Modern practices build upon decades of accumulated knowledge and experience\n\n" +
                       "Your presentation might contain specific historical details — would you like me to check?";
            }

            if (msg.Contains("example") || msg.Contains("types") || msg.Contains("kinds"))
            {
                return "Here are some general categories and examples:\n\n" +
                       "• Type 1: Foundational/basic applications\n" +
                       "• Type 2: Intermediate implementations with moderate complexity\n" +
                       "• Type 3: Advanced/sophisticated use cases\n" +
                       "• Real-world examples can be found across various industries and contexts\n\n" +
                       "For specific examples related to your presentation topic, check your slides or ask me about them!";
            }

            if (msg.Contains("difference") || msg.Contains("compare") || msg.Contains("versus"))
            {
                return "Here's a general comparison framework:\n\n" +
                       "• Concept A typically focuses on [specific approach/characteristics]\n" +
                       "• Concept B emphasizes [alternative approach/different characteristics]\n" +
                       "• Key differences include scope, methodology, and intended outcomes\n" +
                       "• Both have their strengths and are suited to different contexts\n\n" +
                       "Would you like me to look at your presentation slides for more specific comparisons?";
            }

            return "That's an interesting question! Here's what I can share:\n\n" +
                   "• This is a multifaceted topic with various dimensions to consider\n" +
                   "• Key aspects include theoretical foundations, practical applications, and future developments\n" +
                   "• Understanding this area requires looking at it from multiple perspectives\n" +
                   "• There are ongoing developments and emerging trends to be aware of\n\n" +
                   "I'm currently in offline mode, so my answers are more general. " +
                   "For more specific information, ask me about your presentation slides or try again when the AI service is fully connected.";
        }

        // ── Rule-based response builders ─────────────────────────────────────────
        private static string BuildExplainResponse(SlideInfo s)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"📋 **Slide {s.Number}: {s.Title}**\n");
            if (s.BulletPoints.Count > 0)
            {
                sb.AppendLine("This slide covers:");
                foreach (var bp in s.BulletPoints)
                    sb.AppendLine($"• {bp}");
                sb.AppendLine();
                sb.AppendLine($"**Summary:** Slide {s.Number} focuses on \"{s.Title}\", " +
                    $"presenting {s.BulletPoints.Count} key points. " +
                    "It provides structured insight into this aspect of the presentation topic.");
            }
            else
            {
                sb.AppendLine($"This slide introduces the topic of **{s.Title}**.");
            }
            return sb.ToString().Trim();
        }

        private static string BuildShorterResponse(SlideInfo s)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"✂️ **Slide {s.Number} — Concise Version:**\n");
            sb.AppendLine($"**{s.Title}**");
            int take = Math.Min(3, s.BulletPoints.Count);
            for (int i = 0; i < take; i++)
            {
                var bp = s.BulletPoints[i];
                var trimmed = bp.Length > 80 ? bp[..77] + "…" : bp;
                var dot = trimmed.IndexOf('.');
                if (dot > 20 && dot < trimmed.Length - 1) trimmed = trimmed[..(dot + 1)];
                sb.AppendLine($"• {trimmed}");
            }
            sb.AppendLine("\n*Tip: To apply this, click **Edit** on Slide " + s.Number + " and replace the bullet points.*");
            return sb.ToString().Trim();
        }

        private static string BuildExpandResponse(SlideInfo s)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"📖 **Slide {s.Number} — Expanded Version:**\n");
            sb.AppendLine($"**{s.Title}**\n");
            foreach (var bp in s.BulletPoints)
            {
                sb.AppendLine($"• {bp}");
                sb.AppendLine($"  ↳ *This point highlights a critical aspect of {s.Title.ToLower()} " +
                    "and could be expanded with supporting data or examples.*");
            }
            sb.AppendLine("\n• Additional considerations: real-world applications, case studies, and quantifiable metrics.");
            sb.AppendLine("\n*Tip: Click **Edit** on Slide " + s.Number + " to apply these additions.*");
            return sb.ToString().Trim();
        }

        private static string BuildImproveResponse(SlideInfo s)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"⭐ **Slide {s.Number} — Improvement Suggestions:**\n");
            sb.AppendLine($"Current title: *\"{s.Title}\"*");
            sb.AppendLine($"Suggested title: *\"{s.Title}: Key Insights & Strategic Implications\"*\n");
            sb.AppendLine("**Enhanced bullet points:**");
            foreach (var bp in s.BulletPoints)
            {
                sb.AppendLine($"• {bp} *(add a supporting statistic or real-world example)*");
            }
            sb.AppendLine("\n**General tips:**");
            sb.AppendLine("• Use active voice for stronger impact");
            sb.AppendLine("• Limit each bullet to one clear idea");
            sb.AppendLine("• Add a transition sentence to connect to the next slide");
            return sb.ToString().Trim();
        }

        private static string BuildRewriteResponse(SlideInfo s)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"🔄 **Slide {s.Number} — Rewritten (Professional Style):**\n");
            sb.AppendLine($"**{s.Title}: An Executive Overview**\n");
            foreach (var bp in s.BulletPoints)
            {
                var words = bp.Split(' ');
                var first = words.Length > 0 ? char.ToUpper(words[0][0]) + words[0][1..] : bp;
                sb.AppendLine($"• {first} — a pivotal consideration for strategic alignment.");
            }
            sb.AppendLine("\n*Click **Edit** on Slide " + s.Number + " to apply these changes.*");
            return sb.ToString().Trim();
        }

        private static string BuildSlideListResponse(List<SlideInfo> slides)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"📚 **All {slides.Count} Slides:**\n");
            foreach (var s in slides)
                sb.AppendLine($"**Slide {s.Number}:** {s.Title}");
            sb.AppendLine("\nAsk me to explain, improve, or shorten any slide!");
            return sb.ToString().Trim();
        }

        private static string BuildPresentationSummary(List<SlideInfo> slides)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"🗂️ **Presentation Overview — {slides.Count} slides:**\n");
            foreach (var s in slides)
            {
                sb.AppendLine($"• **Slide {s.Number}:** {s.Title}");
                if (s.BulletPoints.Count > 0)
                    sb.AppendLine($"  ↳ {s.BulletPoints[0]}");
            }
            return sb.ToString().Trim();
        }

        // ── Parse slides from the context string ─────────────────────────────────
        private static List<SlideInfo> ParseSlidesFromContext(string ctx)
        {
            var list = new List<SlideInfo>();
            if (string.IsNullOrWhiteSpace(ctx)) return list;

            var pattern = new Regex(
                @"---\s*Slide\s+(\d+):\s*(.+?)\s*---\n(.*?)(?=---\s*Slide|\z)",
                RegexOptions.Singleline | RegexOptions.IgnoreCase);

            foreach (Match m in pattern.Matches(ctx))
            {
                var si = new SlideInfo
                {
                    Number = int.Parse(m.Groups[1].Value),
                    Title = m.Groups[2].Value.Trim()
                };

                var body = m.Groups[3].Value;
                var bpMatch = Regex.Match(body, @"Bullet Points:\n(.*?)(?=\n\n|\z)", RegexOptions.Singleline);
                if (bpMatch.Success)
                {
                    foreach (Match bp in Regex.Matches(bpMatch.Groups[1].Value, @"•\s*(.+)"))
                        si.BulletPoints.Add(bp.Groups[1].Value.Trim());
                }
                else
                {
                    foreach (Match bp in Regex.Matches(body, @"•\s*(.+)"))
                        si.BulletPoints.Add(bp.Groups[1].Value.Trim());
                }

                list.Add(si);
            }

            return list;
        }

        private class SlideInfo
        {
            public int Number { get; set; }
            public string Title { get; set; } = string.Empty;
            public List<string> BulletPoints { get; set; } = new();
        }
    }
}
