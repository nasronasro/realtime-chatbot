using Microsoft.Extensions.AI;
using OllamaSharp;
namespace realtime_chatbot.Services
{
    public class ChatService
    {
        private readonly IOllamaApiClient _ollama;

        public ChatService(IOllamaApiClient ollama)
        {
            _ollama = ollama;
        }

        public async IAsyncEnumerable<string> GetStreamingResponse(string userPrompt)
        {
            if (string.IsNullOrWhiteSpace(userPrompt) || userPrompt.Length > 500)
            {
                yield return "Error: Input is too long or empty.";
                yield break; 
            }

            string safePrompt = $"Instruction: You are a very friendly assistant. Answer concisely. User says: {userPrompt}";

            await foreach (var response in _ollama.GenerateAsync(safePrompt))
            {
                // OllamaSharp sends chunks; we only want the text "Response" part
                yield return response.Response;
            }
        }
    }
}
