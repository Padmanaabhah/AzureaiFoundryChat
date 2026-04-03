using Azure;
using Azure.AI.OpenAI;
using Microsoft.Extensions.AI; 
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MyChatapp;
using OpenAI.Models;

var host = Host.CreateApplicationBuilder(args);
host.Configuration.AddUserSecrets<Program>();

var endpoint = host.Configuration["Chat:OpenAI:Endpoint"] ?? throw new InvalidOperationException("Configuration value 'Chat:OpenAI:Endpoint' is missing. Please ensure it is set in user secrets or app configuration.");
//create a variable for apikey similarly
var apiKey = host.Configuration["Chat:OpenAI:ApiKey"] ?? throw new InvalidOperationException("Configuration value 'Chat:OpenAI:ApiKey' is missing. Please ensure it is set in user secrets or app configuration.");

var client = new AzureOpenAIClient(
    new Uri(endpoint),
    new AzureKeyCredential(apiKey),
    new AzureOpenAIClientOptions(AzureOpenAIClientOptions.ServiceVersion.V2024_10_21)
    );

var model = "gpt-4.1-mini";

IChatClient innerClient = client.GetChatClient(model).AsIChatClient();

host.Services.AddHttpClient();
host.Services.AddChatClient(innerClient);
//host.Services.AddHostedService<ChatAppClass>();
host.Services.AddHostedService<WebChatApp>();


var app = host.Build();
await app.RunAsync();



