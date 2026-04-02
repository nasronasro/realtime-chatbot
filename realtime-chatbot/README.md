# Realtime Chatbot

A real-time chatbot application built with ASP.NET Core, SignalR, and Ollama integration for streaming AI responses.

## Features

- Real-time chat using WebSockets via SignalR
- Streaming responses from DeepSeek AI model through Ollama
- CORS configured for frontend integration
- Input validation and safety measures

## Prerequisites

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Ollama](https://ollama.ai/) installed and running
- DeepSeek model: `deepseek-r1:1.5b` (run `ollama pull deepseek-r1:1.5b`)

## Installation

1. Clone the repository:
   ```bash
   git clone <your-repository-url>
   cd realtime-chatbot
   ```

2. Restore NuGet packages:
   ```bash
   dotnet restore
   ```

3. Ensure Ollama is running with the required model:
   ```bash
   ollama serve
   ollama pull deepseek-r1:1.5b
   ```

## Running the Application

1. Start the application:
   ```bash
   dotnet run
   ```

2. The server will start on `https://localhost:5001` (or the port configured in `launchSettings.json`)

## Usage

The application provides a SignalR hub at `/chathub` for real-time communication.

### Connecting to the Hub

Connect to the SignalR hub from your frontend application. The CORS policy allows connections from `http://localhost:5173`.

### Sending Messages

Call the `SendMessage` method on the hub with a user prompt string. The server will stream the AI response back via the `ReceiveChunk` event.

Example (JavaScript):
```javascript
const connection = new signalR.HubConnectionBuilder()
    .withUrl('/chathub')
    .build();

connection.on('ReceiveChunk', (chunk) => {
    console.log('Received chunk:', chunk);
    // Append chunk to chat UI
});

await connection.start();
await connection.invoke('SendMessage', 'Hello, how are you?');
```

## Configuration

- Ollama endpoint: Configured to `http://localhost:11434`
- Model: `deepseek-r1:1.5b`
- CORS origins: `http://localhost:5173`

Modify these settings in `Program.cs` or `appsettings.json` as needed.

## Project Structure

- `Controllers/`: ASP.NET Core controllers (currently empty)
- `Hubs/ChatHub.cs`: SignalR hub for chat functionality
- `Services/ChatService.cs`: Service for handling AI interactions
- `Program.cs`: Application entry point and configuration
- `appsettings.json`: Application settings
