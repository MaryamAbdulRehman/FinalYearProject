using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using FYPProject.Models;
using FYPProject.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace FYPProject.Controllers.Api
{
    [ApiController]
    [Route("api/chatbot")]
    [AllowAnonymous]   // Auth is handled at Dashboard level; chatbot endpoint is open
    public class ChatbotController : ControllerBase
    {
        // In-memory conversation history per session (server process lifetime)
        private static readonly ConcurrentDictionary<string, List<ChatMessage>>
            _conversationHistory = new();

        private readonly IChatbotService         _chatbotService;
        private readonly ILogger<ChatbotController> _logger;

        public ChatbotController(
            IChatbotService          chatbotService,
            ILogger<ChatbotController> logger)
        {
            _chatbotService = chatbotService;
            _logger         = logger;
        }

        // ── POST /api/chatbot/message ────────────────────────────────────────────
        [HttpPost("message")]
        public async Task<IActionResult> Message([FromBody] ChatbotRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Message))
                return BadRequest(new { reply = "Please enter a message." });

            // Sanitise session ID
            var sessionId = string.IsNullOrWhiteSpace(request.SessionId)
                ? Guid.NewGuid().ToString()
                : request.SessionId.Trim();

            // Retrieve or create history for this session
            var history = _conversationHistory.GetOrAdd(sessionId, _ => new List<ChatMessage>());

            lock (history)
            {
                history.Add(new ChatMessage
                {
                    Role      = "user",
                    Content   = request.Message,
                    Timestamp = DateTime.Now
                });
            }

            _logger.LogInformation(
                "[ChatbotController] Session={SessionId} | SlideContext={HasContext} | Message={Message}",
                sessionId,
                !string.IsNullOrEmpty(request.SlideContext),
                request.Message.Length > 80 ? request.Message[..80] + "…" : request.Message);

            string reply;
            try
            {
                reply = await _chatbotService.GetResponseAsync(
                    request.Message,
                    history,
                    request.SlideContext ?? "");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[ChatbotController] Service error for session {SessionId}", sessionId);
                reply = "Sorry, I encountered an error. Please try again.";
            }

            lock (history)
            {
                history.Add(new ChatMessage
                {
                    Role      = "assistant",
                    Content   = reply,
                    Timestamp = DateTime.Now
                });

                // Cap history at 20 turns to save memory
                if (history.Count > 20)
                    history.RemoveRange(0, history.Count - 20);
            }

            return Ok(new { reply, sessionId });
        }

        // ── GET /api/chatbot/health  (optional – useful for debugging) ───────────
        [HttpGet("health")]
        public IActionResult Health()
        {
            return Ok(new
            {
                status    = "ok",
                service   = "Mind2Deck Chatbot",
                sessions  = _conversationHistory.Count,
                timestamp = DateTime.UtcNow
            });
        }
    }
}
