import React from 'react';

const Message = ({ role, text, isStreaming }) => {
  let className = 'message';
  if (role === 'user') className += ' user-message';
  else if (role === 'assistant') className += ' assistant-message';
  else if (role === 'error') className += ' error-message';
  else if (role === 'system') className += ' system-message';

  if (isStreaming) className += ' streaming';

  let prefix = '';
  if (role === 'user') prefix = '🧑 You: ';
  else if (role === 'assistant') prefix = '🤖 DeepSeek: ';
  else if (role === 'error') prefix = '⚠️ ';
  else if (role === 'system') prefix = 'ℹ️ ';

  return (
    <div className={className}>
      {prefix}{text}
    </div>
  );
};

export default Message;