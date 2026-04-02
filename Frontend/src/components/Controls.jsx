import React from 'react';

const Controls = ({ onCancel, onClear, isGenerating }) => {
  return (
    <div className="controls">
      <button onClick={onCancel} disabled={!isGenerating} className="cancel-btn">
        ⏹️ Cancel
      </button>
      <button onClick={onClear} disabled={isGenerating} className="clear-btn">
        🗑️ Clear Chat
      </button>
    </div>
  );
};

export default Controls;