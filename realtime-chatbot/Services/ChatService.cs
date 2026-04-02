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
            bool conciseMode = false,
            bool instantMode = false,
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            // Determine system prompt and parameters based on both flags
            string systemPrompt;
            float temperature;
            int maxTokens;
            bool filterThinking = instantMode;

            if (instantMode && conciseMode)
            {
                systemPrompt = "You are a helpful assistant. Provide the final answer directly and keep it very short (1 sentence if possible). No thinking, no extra words.";
                temperature = 0.5f;
                maxTokens = 256;
            }
            else if (instantMode && !conciseMode)
            {
                systemPrompt = "You are a helpful assistant. Provide the final answer directly without any internal reasoning,  tags, or extra commentary. Just give the answer immediately.";
                temperature = 0.6f;
                maxTokens = 512;
            }
            else if (!instantMode && conciseMode)
            {
                systemPrompt = "You are a friendly assistant. Keep answers short (1-2 sentences) but complete.";
                temperature = 0.7f;
                maxTokens = 256;
            }
            else // normal mode
            {
                systemPrompt = "You are a friendly, helpful assistant. Give clear, natural answers.";
                temperature = 0.85f;
                maxTokens = 768;
            }

            var history = _histories.GetOrAdd(connectionId, _ => new List<ChatMessage>
            {
                new(ChatRole.System, systemPrompt)
            });

            if (string.IsNullOrWhiteSpace(userPrompt) || userPrompt.Length > 500)
            {
                yield return "Error: Input is too long or empty.";
                yield break;
            }

            history.Add(new ChatMessage(ChatRole.User, userPrompt));

            var fullResponse = new StringBuilder();
            var options = new ChatOptions
            {
                Temperature = temperature,
                TopP = 0.9f,
                MaxOutputTokens = maxTokens,
                StopSequences = new[] { "\nUser:", "\nuser:" }
            };

            bool hasYieldedAnything = false;

            // For instant mode, filter out thinking tags
            if (filterThinking)
            {
                await foreach (var chunk in GetStreamingResponseFilteredAsync(history, options, cancellationToken))
                {
                    if (!string.IsNullOrEmpty(chunk))
                    {
                        fullResponse.Append(chunk);
                        yield return chunk;
                        hasYieldedAnything = true;
                    }
                }
            }
            else
            {
                await foreach (var chunk in _chatClient.GetStreamingResponseAsync(history, options, cancellationToken))
                {
                    if (!string.IsNullOrEmpty(chunk.Text))
                    {
                        fullResponse.Append(chunk.Text);
                        yield return chunk.Text;
                        hasYieldedAnything = true;
                    }
                }
            }

            // If no text was yielded at all, provide a fallback message
            if (!hasYieldedAnything)
            {
                string fallback = "⚠️ The model did not generate any response. Please try rephrasing your question or disabling 'Instant mode'.";
                yield return fallback;
                fullResponse.Append(fallback);
            }

            history.Add(new ChatMessage(ChatRole.Assistant, fullResponse.ToString()));

            // Trim history to last 10 exchanges
            const int MaxExchanges = 10;
            int maxMessages = 1 + (MaxExchanges * 2);
            if (history.Count > maxMessages)
            {
                int excess = history.Count - maxMessages;
                history.RemoveRange(1, excess);
            }
        }

        public void ClearHistory(string connectionId)
        {
            _histories.TryRemove(connectionId, out _);
        }

        private async IAsyncEnumerable<string> GetStreamingResponseFilteredAsync(
            IList<ChatMessage> history,
            ChatOptions options,
            [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            var buffer = new StringBuilder();
            bool insideThink = false;
            bool hasYieldedAnything = false;

            await foreach (var chunk in _chatClient.GetStreamingResponseAsync(history, options, cancellationToken))
            {
                if (string.IsNullOrEmpty(chunk.Text)) continue;

                buffer.Append(chunk.Text);
                string current = buffer.ToString();

                // Detect opening of thinking tag ( e.g. " " )
                if (!insideThink && current.Contains(""))
                {
                    insideThink = true;
                    int idx = current.IndexOf("") + 7;
                    buffer.Clear();
                    if (idx < current.Length)
                        buffer.Append(current.Substring(idx));
                    continue;
                }

                // Detect closing of thinking tag ( " " )
                if (insideThink && current.Contains(""))
                {
                    insideThink = false;
                    int idx = current.IndexOf("") + 8;
                    buffer.Clear();
                    if (idx < current.Length)
                        buffer.Append(current.Substring(idx));
                    continue;
                }

                // If not inside think, yield whatever is in buffer
                if (!insideThink && buffer.Length > 0)
                {
                    string toYield = buffer.ToString();
                    buffer.Clear();
                    yield return toYield;
                    hasYieldedAnything = true;
                }
            }

            // After stream ends, if anything left in buffer and not inside think, yield it
            if (!insideThink && buffer.Length > 0)
            {
                yield return buffer.ToString();
                hasYieldedAnything = true;
            }

            // If nothing was yielded (e.g., only thinking tokens and no final answer), fallback
            if (!hasYieldedAnything)
            {
                yield return "⚠️ The model generated only internal reasoning with no answer. Try disabling 'Instant mode' for this question.";
            }
        }
    }
}