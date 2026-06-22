using System;
using System.Collections.Generic;

namespace FYPProject.Models
{
    // ── Incoming request from the client ──────────────────────
    public class ChatbotRequest
    {
        public string Message    { get; set; } = string.Empty;
        public string SessionId  { get; set; } = string.Empty;
        /// <summary>
        /// Full slide-context block built by Mind2DeckChatbot.buildContextString()
        /// in chatbot.js. Empty string when no slides are loaded.
        /// </summary>
        public string SlideContext { get; set; } = string.Empty;
    }

    // ── A single turn in conversation history ─────────────────
    public class ChatMessage
    {
        public string    Role      { get; set; } = string.Empty;   // "user" | "assistant"
        public string    Content   { get; set; } = string.Empty;
        public DateTime  Timestamp { get; set; } = DateTime.Now;
    }
}
