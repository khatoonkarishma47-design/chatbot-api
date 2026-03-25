namespace ChatbotAPI.Models
{
    public class ChatMessage
    {
        public string Role { get; set; } = string.Empty; // "user" or "assistant"
        public string Content { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    public class ChatRequest
    {
        public string Message { get; set; } = string.Empty;
        public string? Topic { get; set; }
        public List<ChatMessage> ConversationHistory { get; set; } = new();
    }

    public class ChatResponse
    {
        public string Response { get; set; } = string.Empty;
        public string? FollowUpQuestion { get; set; }
        public string CurrentTopic { get; set; } = string.Empty;
    }
}
