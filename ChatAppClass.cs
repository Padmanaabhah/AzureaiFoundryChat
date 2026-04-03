using Microsoft.Extensions.AI;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Text;
using Azure.AI.OpenAI;

namespace MyChatapp
{
    public class ChatAppClass(IChatClient ai, IHostApplicationLifetime hostApplicationLifetime) : BackgroundService
    {
        private static bool exitRequested = false;
        List<ChatMessage> history = [];

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        { 
            Console.CancelKeyPress += (sender, e) =>
            {
                Console.WriteLine("Cancellation requested. Stopping the application...");
                e.Cancel = true;
                exitRequested = true;
                hostApplicationLifetime.StopApplication();
            };

            ChatMessage systemMessage = new ChatMessage(ChatRole.System, "You are an AI application trying to answer the user's query");
            history.Add(systemMessage);
            ChatResponse response = await ai.GetResponseAsync(history);
            Console.WriteLine($"ai {response.Text}");

            while (!stoppingToken.IsCancellationRequested) 
            {
                Console.WriteLine("Prompt: ");
                string? userInput = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(userInput) || exitRequested)
                {
                    break;
                }

                ChatMessage userMessage = new ChatMessage(ChatRole.User, userInput);
                history.Add(userMessage);
                ChatResponse userResponse = await ai.GetResponseAsync(history, cancellationToken: stoppingToken);
                history.AddMessages(userResponse);
                Console.WriteLine($"ai: {userResponse.Text}");
                foreach (var message in userResponse.Messages)
                {
                    Console.WriteLine($"ai: {message.Role} {message.Text}");
                }
            }
        }
    }
}
