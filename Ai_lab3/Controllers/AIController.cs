using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace Ai_lab3.Controllers
{
    [Route("AI/[action]")]
    [ApiController]
    public class AIController : ControllerBase
    {
        private IConfiguration configuration;
        private Kernel kernel;
        private ChatHistory history;

        public AIController(IConfiguration _configuration, Kernel _kernel, ChatHistory _history)
        {
            configuration = _configuration;
            kernel = _kernel;
            history = _history;
        }


        [HttpPost]
        public async Task<string> Index([FromForm] string prompt)
        {
            var chat = kernel.GetRequiredService<IChatCompletionService>("openai");

            history.AddSystemMessage("you are cooking assistent");

            history.AddUserMessage(prompt);

            var setting = new OpenAIPromptExecutionSettings()
            {
                Temperature = 0.2,
                MaxTokens = 250
            };

            var response = await chat.GetChatMessageContentAsync(history , setting);

            history.AddAssistantMessage(response.Content!);

            return response.Content!;
        }
    }
}
