# Mind2Deck Improvements - TODO

## Phase 1: PPT Generation Fix - Authentic & High-Quality Data
- [x] Update `Services/HuggingFaceTextGenerationService.cs`
  - [x] Replace static templates with actual HuggingFace API calls
  - [x] Create robust prompt engineering for slide generation
  - [x] Parse API response into proper slide structure
  - [x] Improve fallback templates with authentic content


## Phase 2: Chatbot Fix - Answer All Question Types
- [x] Update `Services/ChatbotService.cs`
  - [x] Improve `BuildRuleBasedResponse` to handle general knowledge questions
  - [x] Add topic detection and general Q&A logic
  - [x] Improve HuggingFace API integration (more tokens, better params)
  - [x] Update system prompt for broader question handling

- [x] Update `wwwroot/js/chatbot.js`
  - [x] Update welcome message to mention general questions
  - [x] Update quick-chips with general question examples



## Phase 3: Testing & Verification
- [x] Build verification - 0 errors, 0 warnings ✓
- [ ] Test PPT generation with various topics
- [ ] Test chatbot with different question types
- [ ] Verify fallback works when API unavailable
