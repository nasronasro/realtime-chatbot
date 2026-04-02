using Microsoft.Extensions.AI;
using OllamaSharp;
using realtime_chatbot.Hubs;
using realtime_chatbot.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Register SignalR
builder.Services.AddSignalR();

builder.Services.AddSingleton<IChatClient>(new OllamaApiClient(
    new Uri("http://localhost:11434"),
    "deepseek-r1:1.5b"));

// Register our Service
builder.Services.AddScoped<ChatService>();
builder.Services.AddCors(options => {
    options.AddDefaultPolicy(policy => {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // Required for SignalR
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();
app.UseAuthorization(); 
app.UseCors();
app.MapHub<ChatHub>("/chathub");
app.Run();
