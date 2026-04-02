#  Real-time AI Chatbot (Assistant)

A high-performance, full-stack chatbot application featuring a **.NET 10** backend and a **Vite** frontend. It uses **SignalR** for real-time WebSocket communication and **Ollama** to stream AI responses from the **DeepSeek-R1** model.

##  Project Structure

```
.
├── Backend/                # ASP.NET Core SignalR Server
│   ├── Hubs/               # SignalR ChatHub logic
│   ├── Services/           # Ollama & AI integration services
│   └── Program.cs          # .NET 10 Configuration & CORS
└── Frontend/               # Vite + JavaScript/React UI
    ├── src/
    │   ├── main.js         # UI Logic & Event Handlers
    │   ├── services/       # chatSignalR.js (Socket management)
    │   └── style.css       # Dark-themed UI styles
    └── .env                # Environment variables
```

##  Features

- **Streaming Responses:** AI tokens are sent via SignalR `ReceiveChunk` events for zero-latency feel.
    
- **Local AI:** Integrated with Ollama to run `deepseek-r1:1.5b` locally.
    
- **Resilient Connections:** Automatic SignalR reconnection logic in the frontend.
    
- **Modern UI:** Responsive dark-themed interface with "Enter-to-send" support.
    

##  Prerequisites

- **Backend:** [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0 "null")
    
- **Frontend:** [Node.js](https://nodejs.org/ "null") (v18+)
    
- **AI Engine:** [Ollama](https://ollama.ai/ "null")
    
- **Model:** `deepseek-r1:1.5b` (Run `ollama pull deepseek-r1:1.5b`)
    

##  Installation & Setup

### 1. Backend Setup

1. Navigate to the backend folder:
    
    ```
    cd realtime-chatbot
    ```
    
2. Ensure Ollama is serving the model:
    
    ```
    ollama serve
    ```
    
3. Run the server:
    
    ```
    dotnet run
    ```
    
    _The server typically starts on `https://localhost:7274` (check `launchSettings.json`)._
    

### 2. Frontend Setup

1. Navigate to the frontend folder:
    
    ```
    cd Frontend
    ```
    
2. Install dependencies:
    
    ```
    npm install
    ```
    
3. Configure your `.env` file:
    
    ```
    VITE_API_BASE_URL=https://localhost:{YourPort}
    VITE_CHAT_HUB_PATH=/chathub
    ```
    
4. Start the development server:
    
    ```
    npm run dev
    ```
    

##  Usage

### SignalR Communication Flow

1. **Client Connects:** The frontend calls `startConnection()` on page load.
    
2. **User Sends Message:** The client invokes `SendMessage(prompt)` on the Hub.
    
3. **Server Streams:** The backend calls Ollama and broadcasts `ReceiveChunk` back to the specific user.
    
4. **UI Updates:** The frontend appends each chunk to the active message bubble in real-time.
    

### Example Listener (JS)

```
connection.on('ReceiveChunk', (chunk) => {
    const outputDiv = document.getElementById('chat-output');
    outputDiv.innerHTML += chunk; 
});
```

##  Configuration Notes

- **CORS:** Configured in `Program.cs` to allow `http://localhost:5173` (Vite's default port).
    
- **Ollama Endpoint:** Defaulted to `http://localhost:11434`.
    
- **SSL:** Run `dotnet dev-certs https --trust` if you encounter connection refused errors on Windows.
    

##  License

Developed as part of the **Boto Assistant** project (PFE 2026).