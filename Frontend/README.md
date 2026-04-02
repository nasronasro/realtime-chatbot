# SignalR-ChatBot Frontend

A real-time chatbot frontend built with Vite, using SignalR for streaming responses.

## Project Structure

```
Frontend/
├── index.html          # Main HTML page
├── package.json        # Dependencies and scripts
├── public/
│   └── chatbot-icon.svg # Favicon
├── src/
│   ├── main.js         # App logic and event handlers
│   ├── style.css       # Dark theme styles
│   └── services/
│       ├── chatSignalR.js  # SignalR service for chat
│       └── README.md       # Service documentation
└── README.md           # This file
```

## Files Explanation

### index.html
- Basic HTML structure with input, button, and output div.
- Links to CSS and JS modules.
- Includes SVG favicon.

### src/main.js
- Imports SignalR service functions.
- Selects DOM elements.
- Starts SignalR connection on load.
- Defines `sendMessage` function to handle sending prompts and updating UI.
- Adds click listener to send button and keydown listener for Enter key.

### src/style.css
- Dark theme with GitHub-inspired colors.
- Centers the app container.
- Styles input, button, and output area with black background and white text.

### src/services/chatSignalR.js
- `ChatService` class for managing SignalR connection.
- Methods: `startConnection`, `sendPrompt`, `stopConnection`.
- Exports class and convenience functions for easy use.

## Usage

1. Install dependencies: `npm install`
2. Set environment variables in `.env`:
   ```
   VITE_API_BASE_URL=https://your-backend-url
   VITE_CHAT_HUB_PATH=/chathub
   ```
3. Run dev server: `npm run dev`
4. Open browser and chat!

## Features

- Real-time streaming responses
- Enter key to send messages
- Automatic reconnection
- Modular service for reuse

## Dependencies

- `@microsoft/signalr`: For WebSocket communication
- Vite: For build and dev server

## Backend Requirements

SignalR hub with `SendMessage` method that streams "ReceiveChunk" events.