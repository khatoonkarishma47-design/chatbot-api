using ChatbotAPI.Models;
using ChatbotAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChatbotAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly IChatbotService _chatbotService;

        public ChatController(IChatbotService chatbotService)
        {
            _chatbotService = chatbotService;
        }

        [HttpPost]
        public ActionResult<ChatResponse> SendMessage([FromBody] ChatRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest("Message cannot be empty");
            }

            var response = _chatbotService.ProcessMessage(request);
            return Ok(response);
        }

        [HttpGet("topics")]
        public ActionResult<IEnumerable<string>> GetTopics()
        {
            var topics = new[]
            {
                "technology",
                "science",
                "history",
                "sports",
                "music",
                "movies",
                "food",
                "travel",
                "health",
                "books",
                "general"
            };
            return Ok(topics);
        }
    }
}
