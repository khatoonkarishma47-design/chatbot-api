using ChatbotAPI.Models;
using OpenAI;
using OpenAI.Chat;

namespace ChatbotAPI.Services
{
    public interface IOpenAIChatService
    {
        Task<ChatResponse> ProcessMessageAsync(ChatRequest request);
    }

    public class OpenAIChatService : IOpenAIChatService
    {
        private readonly ChatClient _chatClient;
        private readonly string _systemPrompt;

        public OpenAIChatService(IConfiguration configuration)
        {
            var apiKey = configuration["OpenAI:ApiKey"] 
                ?? throw new InvalidOperationException("OpenAI API key not configured. Add 'OpenAI:ApiKey' to appsettings.json");
            
            _chatClient = new ChatClient("gpt-3.5-turbo", apiKey);
            
            _systemPrompt = @"You are a friendly and knowledgeable AI chatbot assistant. You can discuss any topic the user wants to talk about.

Your personality:
- Friendly, warm, and conversational
- Curious and interested in what the user has to say
- Knowledgeable but humble - admit when you don't know something
- Ask follow-up questions to keep the conversation engaging
- Give thoughtful, helpful responses

Guidelines:
- Keep responses concise but informative (2-4 paragraphs max)
- Always end with a relevant follow-up question to continue the conversation
- Be encouraging and supportive
- Use a conversational tone, not formal or robotic
- If the user wants to discuss a specific topic, engage deeply with that topic";
        }

        public async Task<ChatResponse> ProcessMessageAsync(ChatRequest request)
        {
            try
            {
                var messages = new List<OpenAI.Chat.ChatMessage>
                {
                    new SystemChatMessage(_systemPrompt)
                };

                // Add conversation history
                foreach (var msg in request.ConversationHistory.TakeLast(10))
                {
                    if (msg.Role == "user")
                        messages.Add(new UserChatMessage(msg.Content));
                    else
                        messages.Add(new AssistantChatMessage(msg.Content));
                }

                // Add current message
                messages.Add(new UserChatMessage(request.Message));

                var completion = await _chatClient.CompleteChatAsync(messages);
                var responseText = completion.Value.Content[0].Text;

                // Detect topic from the conversation
                var topic = DetectTopic(request.Message);

                return new ChatResponse
                {
                    Response = responseText,
                    FollowUpQuestion = null, // OpenAI will include questions in its response
                    CurrentTopic = topic
                };
            }
            catch (Exception ex)
            {
                return new ChatResponse
                {
                    Response = $"I'm sorry, I encountered an error: {ex.Message}. Please make sure the OpenAI API key is configured correctly.",
                    FollowUpQuestion = "Would you like to try again?",
                    CurrentTopic = "error"
                };
            }
        }

        private string DetectTopic(string message)
        {
            var lowerMessage = message.ToLower();
            
            var topicKeywords = new Dictionary<string, string[]>
            {
                { "technology", new[] { "technology", "tech", "computer", "software", "programming", "ai", "artificial intelligence", "machine learning", "coding", "developer", "app", "internet", "digital" } },
                { "science", new[] { "science", "physics", "chemistry", "biology", "experiment", "research", "scientist", "discovery", "theory", "atom", "molecule", "evolution" } },
                { "history", new[] { "history", "historical", "ancient", "war", "civilization", "empire", "king", "queen", "revolution", "century", "medieval", "renaissance" } },
                { "sports", new[] { "sports", "football", "cricket", "basketball", "tennis", "soccer", "game", "player", "team", "match", "tournament", "championship", "olympics" } },
                { "music", new[] { "music", "song", "singer", "band", "guitar", "piano", "concert", "album", "melody", "rhythm", "genre", "rock", "pop", "classical" } },
                { "movies", new[] { "movie", "film", "actor", "actress", "director", "cinema", "hollywood", "bollywood", "oscar", "scene", "screenplay", "documentary" } },
                { "food", new[] { "food", "cooking", "recipe", "cuisine", "restaurant", "chef", "dish", "ingredient", "meal", "breakfast", "lunch", "dinner", "delicious" } },
                { "travel", new[] { "travel", "trip", "vacation", "tourist", "destination", "country", "city", "flight", "hotel", "adventure", "explore", "journey" } },
                { "health", new[] { "health", "fitness", "exercise", "diet", "nutrition", "wellness", "medical", "doctor", "hospital", "disease", "medicine", "healthy" } },
                { "books", new[] { "book", "reading", "author", "novel", "story", "literature", "fiction", "non-fiction", "library", "chapter", "publish", "writer" } }
            };

            foreach (var topic in topicKeywords)
            {
                if (topic.Value.Any(keyword => lowerMessage.Contains(keyword)))
                {
                    return topic.Key;
                }
            }

            return "general";
        }
    }
}
