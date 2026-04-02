using Microsoft.AspNetCore.SignalR;
using realtime_chatbot.Services;
using System.Collections.Concurrent;

namespace realtime_chatbot.Hubs
{
    public class ChatHub : Hub
    {
        private readonly ChatService _chatService;
        private static readonly ConcurrentDictionary<string, CancellationTokenSource> _activeStreams = new();

        public ChatHub(ChatService chatService)
        {
            _chatService = chatService;
        }

        public async Task SendMessage(string userPrompt, bool conciseMode = false, bool instantMode = false)
        {
            var connectionId = Context.ConnectionId;
            var cts = new CancellationTokenSource();

            // Store the CTS for this connection, cancelling any previous one
            if (_activeStreams.TryGetValue(connectionId, out var existingCts))
            {
                existingCts.Cancel();
                existingCts.Dispose();
                _activeStreams.TryRemove(connectionId, out _);
            }
            _activeStreams[connectionId] = cts;

            try
            {
                await foreach (var chunk in _chatService.GetStreamingResponse(
                    userPrompt,
                    connectionId,
                    conciseMode,
                    instantMode,
                    cts.Token))
                {
                    await Clients.Caller.SendAsync("ReceiveChunk", chunk);
                }

            }
            finally
            {
                _activeStreams.TryRemove(connectionId, out _);
                cts.Dispose();
            }
        }

        public Task CancelGeneration()
        {
            var connectionId = Context.ConnectionId;
            if (_activeStreams.TryRemove(connectionId, out var cts))
            {
                cts.Cancel();
                cts.Dispose();
            }
            return Task.CompletedTask;
        }

        public Task ClearHistory()
        {
            _chatService.ClearHistory(Context.ConnectionId);
            return Task.CompletedTask;
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            // Clean up when client disconnects
            CancelGeneration();
            await base.OnDisconnectedAsync(exception);
        }
    }
}
