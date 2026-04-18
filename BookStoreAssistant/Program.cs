using Azure;
using Azure.AI.OpenAI;
using BookStoreAssistant;
using BookStoreAssistant.Infrastructure;
using BookStoreAssistant.Workflows;
using BookStoreAssistant.Workflows.Agents;
using Microsoft.EntityFrameworkCore;
using OpenAI.Chat;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
var configuration = builder.Configuration;
builder.Services.AddSingleton<AzureOpenAIClient>(_ => new AzureOpenAIClient(
    new Uri(configuration.GetSection("AzureAI:Endpoint").Value ?? throw new InvalidOperationException("AzureAI:Endpoint")),
    new AzureKeyCredential(configuration.GetSection("AzureAI:Key").Value ?? throw new InvalidOperationException("AzureAI:Key"))
));
builder.Services.AddSingleton<ChatClient>(p => p.GetService<AzureOpenAIClient>()!.GetChatClient(
    configuration.GetSection("AzureAI:Deployment").Value ?? throw new InvalidOperationException("AzureAI:Deployment")
));
builder.Services.AddScoped<BookRecommendationAgentBuilder>();
builder.Services.AddScoped<BookOrderAgentBuilder>();
builder.Services.AddScoped<IBookRecommendationService, BookRecommendationService>();
builder.Services.AddScoped<IBookOrderService, BookOrderService>();
builder.Services.AddScoped<OrderBookWorkflowBuilder>();
builder.Services.AddScoped<BookOrderWorkflowRunner>();
builder.Services.AddDbContext<BookAgentDbContext>(options =>
    options.UseNpgsql(configuration.GetConnectionString("DBConnection")));
builder.Services.AddScoped<IConversationStore, DbConversationStore>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();