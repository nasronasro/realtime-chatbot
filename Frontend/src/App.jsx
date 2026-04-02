import React from 'react';
import { useSignalR } from './hooks/useSignalR';
import ChatMessages from './components/ChatMessages';
import ChatInput from './components/ChatInput';
import Controls from './components/Controls';
import './styles/App.css';

function App() {
  const { messages, isGenerating, status, sendMessage, cancel, clear } = useSignalR();

  return (
    <div className="app">
      <header className="app-header">
        <h1>DeepSeek R1 Chatbot</h1>
      </header>
      <main className="chat-main">
        <ChatMessages messages={messages} />
        <div className="status-bar">{status}</div>
        <ChatInput onSend={sendMessage} isGenerating={isGenerating} />
        <Controls onCancel={cancel} onClear={clear} isGenerating={isGenerating} />
      </main>
    </div>
  );
}

export default App;