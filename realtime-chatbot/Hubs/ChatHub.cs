using Microsoft.AspNetCore.SignalR;
using realtime_chatbot.Services;

namespace realtime_chatbot.Hubs
{
    public class ChatHub : Hub
    {
        private readonly ChatService _chatService;
        public ChatHub(ChatService chatService)
        {
            _chatService = chatService;
        }

        public async Task SendMessage(string userPrompt)
        {
            var cancellationToken = Context.ConnectionAborted;
            var connectionId = Context.ConnectionId;

            await foreach (var chunk in _chatService.GetStreamingResponse(userPrompt, connectionId, cancellationToken))
            {
                await Clients.Caller.SendAsync("ReceiveChunk", chunk, cancellationToken);
            }
        }
    }
}
