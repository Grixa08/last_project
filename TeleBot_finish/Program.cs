//using TeleBot_finish.Repositories.Implementations;
//using TeleBot_finish.Repositories.Interfaces;
//using TeleBot_finish.settings;
//using Telegram.Bot;

//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.
//builder.Services.AddSingleton<ITelegramBotClient>(sp => new TelegramBotClient(telegramToken));

//builder.Services.AddControllers().AddNewtonsoftJson();

//builder.Services.AddControllers();
//// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();

//builder.Services.Configure<ChatApiSettings>(builder.Configuration.GetSection("ChatApi"));

//builder.Services.AddHttpClient<IChatApiClient, HttpChatApiClient>();

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();
//}

//app.UseHttpsRedirection();

//app.UseAuthorization();

//app.MapControllers();

//app.Run();

//using TeleBot_finish.settings;
//using TeleBot_finish.Repositories.Implementations;
//using TeleBot_finish.Repositories.Interfaces;
//using Telegram.Bot;

//var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddControllers().AddNewtonsoftJson();
//builder.Services.AddSwaggerGen();

//builder.Services.Configure<ChatApiSettings>(builder.Configuration.GetSection("ChatApi"));

//var telegramToken = "8759948723:AAFX-rFoOSabNmjU3t9Thr4KYfOFMkGl9bs";

//builder.Services.AddSingleton<ITelegramBotClient>(sp => new TelegramBotClient(telegramToken));
//builder.Services.AddHttpClient<IChatApiClient, HttpChatApiClient>();
//builder.Services.AddEndpointsApiExplorer();

//// Добавьте эти сервисы
//builder.Services.AddControllers();
//var app = builder.Build();

//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}
//app.UseHttpsRedirection();
//app.MapControllers();

//app.Run();

using Microsoft.Extensions.Options;
using TeleBot_finish.Command;
using TeleBot_finish.Repositories.Implementations;
using TeleBot_finish.Repositories.Interfaces;
using TeleBot_finish.settings;
using Telegram.Bot;

var builder = WebApplication.CreateBuilder(args);
var telegramToken = "8759948723:AAFX-rFoOSabNmjU3t9Thr4KYfOFMkGl9bs";

builder.Services.AddControllers().AddNewtonsoftJson();
builder.Services.AddSwaggerGen();

builder.Services.Configure<ChatApiSettings>(builder.Configuration.GetSection("ChatApi"));
builder.Services.Configure<TelegramSettings>(builder.Configuration.GetSection("TelegramBot"));

builder.Services.AddSingleton<ITelegramBotClient>(serviceProvider =>
{
    var telegramSettings = serviceProvider.GetRequiredService<IOptions<TelegramSettings>>().Value;
    if (string.IsNullOrWhiteSpace(telegramSettings.Token))
        Console.WriteLine("TelegramBot:Token is empty. Configure it in appsettings or env.");

    return new TelegramBotClient(telegramSettings.Token);
});

builder.Services.AddHttpClient<IChatApiClient, HttpChatApiClient>();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSingleton<IBotCommand, StartCommand>();
builder.Services.AddSingleton<TelegramUpdateProcessor>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();