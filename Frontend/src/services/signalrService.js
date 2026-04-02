import * as signalR from "@microsoft/signalr";

class SignalRService {
  constructor() {
    const baseUrl = import.meta.env.VITE_API_BASE_URL || 'https://localhost:7274';
    const hubPath = import.meta.env.VITE_CHAT_HUB_PATH || '/chathub';
    this.hubUrl = `${baseUrl}${hubPath}`;
    this.connection = null;
    this.isGenerating = false;
  }

  async start() {
    if (this.connection && this.connection.state === signalR.HubConnectionState.Connected) {
      return;
    }
    this.connection = new signalR.HubConnectionBuilder()
      .withUrl(this.hubUrl)
      .withAutomaticReconnect()
      .configureLogging(signalR.LogLevel.Information)
      .build();

    try {
      await this.connection.start();
      console.log("SignalR connected");
    } catch (err) {
      console.error("SignalR connection failed:", err);
      setTimeout(() => this.start(), 5000);
    }
  }

  onReceiveChunk(callback) {
    if (!this.connection) return;
    this.connection.off("ReceiveChunk");
    this.connection.on("ReceiveChunk", (chunk) => {
      callback(chunk);
    });
  }

  async sendMessage(prompt, conciseMode, instantMode, onChunk, onDone, onError) {
    await this.start();
    this.isGenerating = true;
    this.onReceiveChunk(onChunk);

    try {
      await this.connection.invoke("SendMessage", prompt, conciseMode, instantMode);
      onDone();
    } catch (err) {
      console.error("SendMessage error:", err);
      onError(err);
    } finally {
      this.isGenerating = false;
    }
  }

  async cancel() {
    if (!this.isGenerating) return;
    try {
      await this.connection.invoke("CancelGeneration");
    } catch (err) {
      console.error("Cancel error:", err);
    }
    this.isGenerating = false;
  }

  async clearHistory() {
    await this.start();
    try {
      await this.connection.invoke("ClearHistory");
    } catch (err) {
      console.error("Clear history error:", err);
    }
  }

  stop() {
    if (this.connection) {
      this.connection.stop();
    }
  }
}

export default new SignalRService();