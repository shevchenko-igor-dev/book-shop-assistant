using Azure;
using Azure.AI.OpenAI;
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