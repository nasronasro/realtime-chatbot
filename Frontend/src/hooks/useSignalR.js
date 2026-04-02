import { useState, useCallback, useRef } from 'react';
import signalRService from '../services/signalrService';

export const useSignalR = () => {
  const [messages, setMessages] = useState([]);
  const [isGenerating, setIsGenerating] = useState(false);
  const [status, setStatus] = useState('● Ready');
  const currentAssistantMessageId = useRef(null);

  const addMessage = (role, text, isStreaming = false) => {
    const newMessage = {
      id: Date.now() + Math.random(),
      role,
      text,
      isStreaming,
    };
    setMessages(prev => [...prev, newMessage]);
    return newMessage.id;
  };

  const updateLastAssistantMessage = (chunk) => {
    setMessages(prev => {
      const lastIndex = prev.length - 1;
      if (lastIndex >= 0 && prev[lastIndex].role === 'assistant') {
        const updated = [...prev];
        updated[lastIndex] = {
          ...updated[lastIndex],
          text: updated[lastIndex].text + chunk,
        };
        return updated;
      } else {
        // No assistant message yet, create one
        return [...prev, { id: Date.now(), role: 'assistant', text: chunk, isStreaming: true }];
      }
    });
  };

  const finalizeAssistantMessage = () => {
    setMessages(prev => {
      const lastIndex = prev.length - 1;
      if (lastIndex >= 0 && prev[lastIndex].role === 'assistant') {
        const updated = [...prev];
        updated[lastIndex] = { ...updated[lastIndex], isStreaming: false };
        return updated;
      }
      return prev;
    });
  };

  const sendMessage = useCallback(async (prompt, conciseMode, instantMode) => {
    if (isGenerating) return;
    // Add user message
    addMessage('user', prompt);
    // Placeholder for assistant streaming
    addMessage('assistant', '', true);
    setIsGenerating(true);
    setStatus('🤔 Thinking...');

    try {
      await signalRService.sendMessage(
        prompt,
        conciseMode,
        instantMode,
        (chunk) => {
          updateLastAssistantMessage(chunk);
          setStatus('✍️ Generating...');
        },
        () => {
          finalizeAssistantMessage();
          setIsGenerating(false);
          setStatus('● Ready');
        },
        (err) => {
          addMessage('error', `Error: ${err.message || 'Unknown error'}`);
          finalizeAssistantMessage();
          setIsGenerating(false);
          setStatus('● Error');
        }
      );
    } catch (err) {
      addMessage('error', `Unexpected error: ${err.message}`);
      setIsGenerating(false);
      setStatus('● Error');
    }
  }, [isGenerating]);

  const cancel = useCallback(async () => {
    if (!isGenerating) return;
    await signalRService.cancel();
    setIsGenerating(false);
    finalizeAssistantMessage();
    addMessage('system', '⏹️ Generation cancelled.');
    setStatus('● Cancelled');
  }, [isGenerating]);

  const clear = useCallback(async () => {
    if (isGenerating) {
      addMessage('error', 'Please wait for current generation to finish before clearing.');
      return;
    }
    await signalRService.clearHistory();
    setMessages([]);
    addMessage('assistant', 'Chat history cleared. Ask me anything!');
    setStatus('● History cleared');
  }, [isGenerating]);

  return { messages, isGenerating, status, sendMessage, cancel, clear };
};