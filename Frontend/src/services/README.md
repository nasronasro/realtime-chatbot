# ChatSignalR Service

A modular SignalR service for real-time chat applications with streaming support.

## Features

- Automatic reconnection
- Streaming message chunks
- Environment-based configuration
- Class-based for easy instantiation

## Usage

### Basic Usage (with default exports)

```javascript
import { startConnection, sendPrompt } from './chatSignalR.js';

// Start connection on app load
startConnection();

// Send a message and handle streaming chunks
await sendPrompt("Hello", (chunk) => {
  console.log(chunk); // Handle each chunk
});
```

### Advanced Usage (instantiate class)

```javascript
import { ChatService } from './chatSignalR.js';

const chat = new ChatService('https://your-api.com/chathub');

await chat.startConnection();
await chat.sendPrompt("Hello", (chunk) => {
  // Handle chunk
});
```

## Constructor Options

- `hubUrl` (string): SignalR hub URL. Defaults to env vars `VITE_API_BASE_URL + VITE_CHAT_HUB_PATH` or `https://localhost:7274/chathub`.

## Methods

- `startConnection()`: Connects to SignalR hub with auto-retry.
- `sendPrompt(prompt, onChunkReceived)`: Sends message and calls callback for each "ReceiveChunk" event.
- `stopConnection()`: Closes the connection.

## Dependencies

- `@microsoft/signalr`

## Environment Variables (optional)

- `VITE_API_BASE_URL`: Base API URL (e.g., `https://localhost:7274`)
- `VITE_CHAT_HUB_PATH`: Hub path (e.g., `/chathub`)

## Backend Requirements

Ensure your SignalR hub has a `SendMessage` method that sends "ReceiveChunk" events:

```csharp
public async Task SendMessage(string message)
{
    // Process message and stream chunks
    await Clients.Caller.SendAsync("ReceiveChunk", chunk);
}
```