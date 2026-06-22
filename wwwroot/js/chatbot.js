// ===================================================
//  MIND2DECK CHATBOT - chatbot.js
//  Slide-context-aware floating assistant
// ===================================================

// ── Session ID (persists during page visit) ──────────
function getSessionId() {
    let id = sessionStorage.getItem('m2d_chatbot_session');
    if (!id) {
        id = 'sess_' + Date.now() + '_' + Math.random().toString(36).substr(2, 9);
        sessionStorage.setItem('m2d_chatbot_session', id);
    }
    return id;
}

// ══════════════════════════════════════════════════════
//  SLIDE CONTEXT MANAGER
//  Called by PresentationEditor.cshtml after slides load
// ══════════════════════════════════════════════════════
window.Mind2DeckChatbot = {
    slideContext: null,
    presentationTitle: null,
    totalSlides: 0,

    /**
     * Called automatically when slides are loaded on the editor page.
     * slidesArray format: [{ number, title, content, bulletPoints[] }, ...]
     */
    setSlideContext: function (title, slidesArray) {
        this.presentationTitle = title;
        this.totalSlides = slidesArray.length;
        this.slideContext = slidesArray;

        console.log('[Mind2Deck Chatbot] Slide context loaded —', slidesArray.length, 'slides');

        // Update the context banner
        var banner = document.getElementById('chatbot-context-banner');
        if (banner) {
            banner.innerHTML = '<i class="fas fa-layer-group"></i> ' +
                slidesArray.length + ' slides loaded: <strong style="color:#D4A017;margin-left:4px;">' +
                this._escapeHtml(title) + '</strong>';
            banner.classList.add('visible');
        }

        // Show a welcome message in the chat
        addBotMessage(
            '✅ <strong>' + slidesArray.length + ' slides</strong> loaded for "<em>' +
            this._escapeHtml(title) + '</em>".<br>' +
            'Ask me anything about your slides OR any general topic! Examples:<br>' +
            '<span style="color:#D4A017">• "Explain Slide 3"</span><br>' +
            '<span style="color:#D4A017">• "Make Slide 2 shorter"</span><br>' +
            '<span style="color:#D4A017">• "What is artificial intelligence?"</span><br>' +
            '<span style="color:#D4A017">• "Tell me about this topic"</span>',
            true   // allowHtml = true
        );

    },

    /**
     * Builds a text block with full slide content for the AI system prompt.
     */
    buildContextString: function () {
        if (!this.slideContext || this.slideContext.length === 0) return '';

        var ctx = 'PRESENTATION CONTEXT:\n';
        ctx += 'Title: ' + (this.presentationTitle || 'Untitled') + '\n';
        ctx += 'Total Slides: ' + this.totalSlides + '\n\n';
        ctx += 'SLIDE CONTENTS:\n';

        this.slideContext.forEach(function (slide) {
            ctx += '--- Slide ' + slide.number + ': ' + slide.title + ' ---\n';
            if (slide.content) ctx += 'Content: ' + slide.content + '\n';
            if (slide.bulletPoints && slide.bulletPoints.length > 0) {
                ctx += 'Bullet Points:\n';
                slide.bulletPoints.forEach(function (bp) {
                    ctx += '  • ' + bp + '\n';
                });
            }
            ctx += '\n';
        });

        return ctx;
    },

    _escapeHtml: function (text) {
        if (!text) return '';
        return text.replace(/&/g, '&amp;').replace(/</g, '<').replace(/>/g, '>');
    }
};

// ══════════════════════════════════════════════════════
//  DOM READY – Wire up chatbot UI
// ══════════════════════════════════════════════════════
document.addEventListener('DOMContentLoaded', function () {

    var toggleBtn  = document.getElementById('chatbot-toggle');
    var chatWindow = document.getElementById('chatbot-window');
    var closeBtn   = document.getElementById('chatbot-close');
    var clearBtn   = document.getElementById('chatbot-clear');
    var inputEl    = document.getElementById('chatbot-input');
    var sendBtn    = document.getElementById('chatbot-send');
    var badge      = document.getElementById('chatbot-badge');

    var isOpen = false;
    var unread = 0;

    // ── Toggle open/close ──
    if (toggleBtn) {
        toggleBtn.addEventListener('click', function () {
            isOpen = !isOpen;
            if (isOpen) {
                chatWindow.classList.add('chatbot-open');
                toggleBtn.innerHTML = '<i class="fas fa-times"></i>';
                toggleBtn.style.animation = 'none';
                unread = 0;
                if (badge) badge.style.display = 'none';
                scrollToBottom();
            } else {
                chatWindow.classList.remove('chatbot-open');
                toggleBtn.innerHTML = '<i class="fas fa-robot"></i><span id="chatbot-badge" style="' +
                    'position:absolute;top:-4px;right:-4px;background:#dc3545;color:#fff;' +
                    'font-size:0.7rem;font-weight:700;border-radius:10px;padding:1px 6px;' +
                    'min-width:18px;text-align:center;display:none;"></span>';
                toggleBtn.style.animation = '';
            }
        });
    }

    if (closeBtn) {
        closeBtn.addEventListener('click', function () {
            isOpen = false;
            chatWindow.classList.remove('chatbot-open');
            toggleBtn.innerHTML = '<i class="fas fa-robot"></i>';
            toggleBtn.style.animation = '';
        });
    }

    if (clearBtn) {
        clearBtn.addEventListener('click', function () {
            var msgs = document.getElementById('chatbot-messages');
            msgs.innerHTML = '';
            // Remove session so history resets
            sessionStorage.removeItem('m2d_chatbot_session');
            addBotMessage('Chat cleared! How can I help you with your presentation?');
        });
    }

    // ── Send on button click ──
    if (sendBtn) {
        sendBtn.addEventListener('click', sendMessage);
    }

    // ── Send on Enter (Shift+Enter for newline) ──
    if (inputEl) {
        inputEl.addEventListener('keydown', function (e) {
            if (e.key === 'Enter' && !e.shiftKey) {
                e.preventDefault();
                sendMessage();
            }
            // Auto-resize textarea
            this.style.height = 'auto';
            this.style.height = Math.min(this.scrollHeight, 100) + 'px';
        });
    }

    // ── Quick-chip click delegation ──
    document.addEventListener('click', function (e) {
        if (e.target.classList.contains('quick-chip')) {
            var txt = e.target.textContent.trim();
            if (inputEl) inputEl.value = txt;
            sendMessage();
        }
    });

    // ── Greeting on load ──
    setTimeout(function () {
        if (!window.Mind2DeckChatbot.slideContext) {
            addBotMessage(
                '👋 Hi! I\'m your <strong>Mind2Deck Assistant</strong>.<br>' +
                'I can answer questions about ANY topic — science, history, technology, business, and more!<br>' +
                'Once your slides are loaded, I can also explain, edit, or improve any slide.<br>' +
                'What would you like to know?',
                true
            );
        }
    }, 800);


    // ── Badge counter helper ──
    window._chatbotIncrementBadge = function () {
        if (!isOpen) {
            unread++;
            var b = document.getElementById('chatbot-badge');
            if (b) {
                b.textContent = unread;
                b.style.display = 'block';
            }
        }
    };
});

// ══════════════════════════════════════════════════════
//  CORE: SEND MESSAGE
// ══════════════════════════════════════════════════════
async function sendMessage() {
    var inputEl = document.getElementById('chatbot-input');
    var sendBtn = document.getElementById('chatbot-send');

    var userText = inputEl ? inputEl.value.trim() : '';
    if (!userText) return;

    addUserMessage(userText);
    inputEl.value = '';
    inputEl.style.height = 'auto';
    if (sendBtn) sendBtn.disabled = true;
    showTypingIndicator();

    // Build context-aware payload
    var slideContext = window.Mind2DeckChatbot.buildContextString();

    var payload = {
        message: userText,
        sessionId: getSessionId(),
        slideContext: slideContext
    };

    try {
        var response = await fetch('/api/chatbot/message', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(payload)
        });

        hideTypingIndicator();

        if (response.ok) {
            var data = await response.json();
            addBotMessage(data.reply || 'Sorry, I could not process that.');
        } else {
            var errData = await response.json().catch(function() { return {}; });
            addBotMessage(errData.reply || 'Server error. Please try again.');
        }
    } catch (err) {
        hideTypingIndicator();
        addBotMessage('⚠️ Connection error. Please check your internet and try again.');
        console.error('[Mind2Deck Chatbot] Fetch error:', err);
    } finally {
        if (sendBtn) sendBtn.disabled = false;
    }
}

// ══════════════════════════════════════════════════════
//  MESSAGE RENDERING HELPERS
// ══════════════════════════════════════════════════════
function addUserMessage(text) {
    var msgs = document.getElementById('chatbot-messages');
    if (!msgs) return;

    var time = new Date().toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
    var div = document.createElement('div');
    div.className = 'chat-msg user-msg';
    div.innerHTML =
        '<div class="msg-avatar"><i class="fas fa-user"></i></div>' +
        '<div>' +
            '<div class="msg-bubble">' + escapeHtmlMsg(text) + '</div>' +
            '<div class="msg-time">' + time + '</div>' +
        '</div>';
    msgs.appendChild(div);
    scrollToBottom();
}

function addBotMessage(text, allowHtml) {
    var msgs = document.getElementById('chatbot-messages');
    if (!msgs) return;

    var time = new Date().toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
    var content = allowHtml ? text : escapeHtmlMsg(text);

    var div = document.createElement('div');
    div.className = 'chat-msg bot-msg';
    div.innerHTML =
        '<div class="msg-avatar"><i class="fas fa-robot"></i></div>' +
        '<div>' +
            '<div class="msg-bubble">' + content + '</div>' +
            '<div class="msg-time">' + time + '</div>' +
        '</div>';
    msgs.appendChild(div);
    scrollToBottom();

    // Increment badge if window is closed
    if (window._chatbotIncrementBadge) window._chatbotIncrementBadge();
}

function showTypingIndicator() {
    var typing = document.getElementById('chatbot-typing');
    if (typing) {
        typing.style.display = 'flex';
        scrollToBottom();
    }
}

function hideTypingIndicator() {
    var typing = document.getElementById('chatbot-typing');
    if (typing) typing.style.display = 'none';
}

function scrollToBottom() {
    var msgs = document.getElementById('chatbot-messages');
    if (msgs) setTimeout(function () { msgs.scrollTop = msgs.scrollHeight; }, 50);
}

function escapeHtmlMsg(text) {
    if (!text) return '';
    return text
        .replace(/&/g, '&amp;')
        .replace(/</g, '<')
        .replace(/>/g, '>')
        .replace(/"/g, '"')
        .replace(/\n/g, '<br>');
}
