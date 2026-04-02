import * as signalR from "@microsoft/signalr";

class ChatService {
  constructor(hubUrl = `${import.meta.env.VITE_API_BASE_URL || 'https://localhost:7274'}${import.meta.env.VITE_CHAT_HUB_PATH || '/chathub'}`) {
    this.hubUrl = hubUrl;
    this.connection = new signalR.HubConnectionBuilder()
      .withUrl(this.hubUrl)
      .withAutomaticReconnect()
      .configureLogging(signalR.LogLevel.Information)
      .build();
  }

  async startConnection() {
    try {
      if (this.connection.state === signalR.HubConnectionState.Disconnected) {
        await this.connection.start();
        console.log("SignalR Connected.");
      }
    } catch (err) {
      console.error("SignalR Connection Error: ", err);
      setTimeout(() => this.startConnection(), 5000);
    }
  }

  async sendPrompt(prompt, onChunkReceived) {
    await this.startConnection();
    this.connection.off("ReceiveChunk");
    this.connection.on("ReceiveChunk", (chunk) => {
      onChunkReceived(chunk);
    });
    try {
      await this.connection.invoke("SendMessage", prompt);
    } catch (err) {
      console.error("Error invoking SendMessage: ", err);
    }
  }

  async stopConnection() {
    if (this.connection) {
      await this.connection.stop();
    }
  }
}

const chatService = new ChatService();

export default chatService;
export const startConnection = () => chatService.startConnection();
export const sendPrompt = (prompt, onChunkReceived) => chatService.sendPrompt(prompt, onChunkReceived);
export const stopConnection = () => chatService.stopConnection();
export { ChatService };