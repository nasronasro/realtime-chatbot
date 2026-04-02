import React, { useState } from 'react';

const ChatInput = ({ onSend, isGenerating }) => {
  const [input, setInput] = useState('');
  const [conciseMode, setConciseMode] = useState(false);
  const [instantMode, setInstantMode] = useState(false);

  const handleSubmit = (e) => {
    e.preventDefault();
    if (!input.trim() || isGenerating) return;
    onSend(input.trim(), conciseMode, instantMode);
    setInput('');
  };

  return (
    <div className="input-area">
      <form onSubmit={handleSubmit} className="input-form">
        <input
          type="text"
          value={input}
          onChange={(e) => setInput(e.target.value)}
          placeholder="Ask DeepSeek..."
          disabled={isGenerating}
        />
        <button type="submit" disabled={isGenerating}>Send</button>
      </form>
      <div className="checkboxes">
        <label>
          <input
            type="checkbox"
            checked={conciseMode}
            onChange={(e) => setConciseMode(e.target.checked)}
          /> ✂️ Concise
        </label>
        <label>
          <input
            type="checkbox"
            checked={instantMode}
            onChange={(e) => setInstantMode(e.target.checked)}
          /> ⚡ Instant
        </label>
      </div>
    </div>
  );
};

export default ChatInput;