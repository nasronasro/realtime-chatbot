import React, { useRef, useEffect } from 'react';
import Message from './Message';

const ChatMessages = ({ messages }) => {
  const bottomRef = useRef(null);

  useEffect(() => {
    bottomRef.current?.scrollIntoView({ behavior: 'smooth' });
  }, [messages]);

  return (
    <div className="messages-container">
      {messages.map((msg) => (
        <Message key={msg.id} role={msg.role} text={msg.text} isStreaming={msg.isStreaming} />
      ))}
      <div ref={bottomRef} />
    </div>
  );
};

export default ChatMessages;