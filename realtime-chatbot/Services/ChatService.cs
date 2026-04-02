using Microsoft.Extensions.AI;
using OllamaSharp;
using OllamaSharp.Models;
namespace realtime_chatbot.Services
{
    public class ChatService
    {
        private readonly IOllamaApiClient _ollama;

        public ChatService(IOllamaApiClient ollama)
        {
            _ollama = ollama;
        }

        public async IAsyncEnumerable<string> GetStreamingResponse(string userPrompt, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(userPrompt) || userPrompt.Length > 500)
            {
                yield return "Error: Input is too long or empty.";
                yield break; 
            }
            
            var request = new GenerateRequest
            {
                Prompt = userPrompt,
                System = "You are a very friendly assistant. Answer concisely.",
                Options = new RequestOptions
                {
                    Temperature = 0.7f,
                    TopP = 0.9f,
                    NumPredict = 256,
                    Stop = new[] { "\nUser:", "\nuser:" } 
                }
            };
            await foreach (var response in _ollama.GenerateAsync(request, cancellationToken))
            {
                if (!string.IsNullOrEmpty(response?.Response))
                    yield return response.Response;
            }
        }
    }
}
