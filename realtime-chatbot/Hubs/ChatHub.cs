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

            await foreach (var chunk in _chatService.GetStreamingResponse(userPrompt, cancellationToken))
            {
                await Clients.Caller.SendAsync("ReceiveChunk", chunk, cancellationToken);
            }
        }
    }
}
