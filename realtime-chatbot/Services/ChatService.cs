using Microsoft.Extensions.AI;
using OllamaSharp;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Text;
using OllamaSharp.Models.Chat;
using ChatRole = Microsoft.Extensions.AI.ChatRole;

namespace realtime_chatbot.Services
{
    public class ChatService
    {
        private readonly IChatClient _chatClient;
        private readonly ConcurrentDictionary<string, List<ChatMessage>> _histories = new();

        public ChatService(IChatClient chatClient)
        {
 
            _chatClient = chatClient;
        }

        public async IAsyncEnumerable<string> GetStreamingResponse(
            string userPrompt,
            string connectionId,
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var history = _histories.GetOrAdd(connectionId, _ => new List<ChatMessage>
            {
                new(Microsoft.Extensions.AI.ChatRole.System, "You are a very friendly assistant. Keep answers short")
            });

            if (string.IsNullOrWhiteSpace(userPrompt) || userPrompt.Length > 500)
            {
                yield return "Error: Input is too long or empty.";
                yield break;
            }

            history.Add(new ChatMessage(Microsoft.Extensions.AI.ChatRole.User, userPrompt));

            var fullResponse = new StringBuilder();
            var options = new ChatOptions
            {
                Temperature = 0.7f,
                TopP = 0.9f,
                MaxOutputTokens = 256,
                StopSequences = new[] { "\nUser:", "\nuser:" }
            };

            await foreach (var chunk in _chatClient.GetStreamingResponseAsync(
                history,
                options,
                cancellationToken))
            {
                if (!string.IsNullOrEmpty(chunk.Text))
                {
                    fullResponse.Append(chunk.Text);
                    yield return chunk.Text;
                }
            }

            history.Add(new ChatMessage(ChatRole.Assistant, fullResponse.ToString()));

            // Trim history if needed
            if (history.Count > 22) // system + 10 exchanges
            {
                var system = history[0];
                history.RemoveRange(1, history.Count - 11);
                history.Insert(0, system);
            }
        }

        public void ClearHistory(string connectionId)
        {
            _histories.TryRemove(connectionId, out _);
        }
    }
}