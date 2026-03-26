using Telegram.Bot;
using Telegram.Bot.Types;

namespace TeleBot_finish.Command
{
    public class StartCommand : IBotCommand
    {
        public string Trigger => "/start";
        public async Task ExecuteAsync(Update update, ITelegramBotClient bot, long chatId)
        {
            await bot.SendTextMessageAsync(chatId, "Привет! Я OpenAI-бот. Отправь сообщение -- я передам его сторонней модели и верну ответ.\n/help для списка команд.");
        }
    }
}
