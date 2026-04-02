import { startConnection, sendPrompt } from './services/chatSignalR';

const inputEl = document.querySelector('#userInput');
const btnEl = document.querySelector('#sendBtn');
const outputEl = document.querySelector('#output');

startConnection();

const sendMessage = async () => {
    const prompt = inputEl.value.trim();
    if (!prompt) return;

    outputEl.innerText = "";
    inputEl.value = "";

    await sendPrompt(prompt, (chunk) => {
        outputEl.innerText += chunk;
    });
};

btnEl.addEventListener('click', sendMessage);

// Send on Enter key press
inputEl.addEventListener('keydown', (event) => {
    if (event.key === 'Enter') {
        sendMessage();
    }
});