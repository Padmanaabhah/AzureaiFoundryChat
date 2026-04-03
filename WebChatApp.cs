using Azure;
using Azure.AI.OpenAI;
using HtmlAgilityPack;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyChatapp
{
    public partial class WebChatApp(HttpClient httpClient, IChatClient ai, IHostApplicationLifetime hostApplicationLifetime) : BackgroundService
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

            ChatMessage systemMessage = new ChatMessage(ChatRole.System, summarizationPrompt);
            systemMessage.Contents.Add(new TextContent("number_of_sentences=4"));
            history.Add(systemMessage); 

            string data = await httpClient.GetStringAsync("https://www.radiometer.in/en-in/products/connect-and-care/quality-manager");

            string paragraphData = string.Empty;
            var htmlDoc = new HtmlDocument();
            htmlDoc.LoadHtml(data);

            var paragraphs = htmlDoc.DocumentNode.SelectNodes("//p");
            if (paragraphs is not null)
            {
                 paragraphData = string.Join("\n", paragraphs.Select(node =>  node.InnerText.Trim()));              
            }

            history.Add(new ChatMessage(ChatRole.Assistant, paragraphData));
            ChatResponse userResponse = await ai.GetResponseAsync(history, cancellationToken: stoppingToken);

            Console.WriteLine("------------------------------");
            Console.WriteLine("AI: " + userResponse.Text);
            Console.WriteLine($"Tokens used: in={userResponse.Usage?.InputTokenCount}, out={userResponse.Usage?.OutputTokenCount}");

            history.AddMessages(userResponse);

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
                userResponse = await ai.GetResponseAsync(history, cancellationToken: stoppingToken);
                history.AddMessages(userResponse); 
                foreach (var message in userResponse.Messages)
                {
                    Console.WriteLine($"ai: {message.Role} {message.Text}");
                }
            }
        }
    }
}
