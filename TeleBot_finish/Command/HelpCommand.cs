using Telegram.Bot;
using Telegram.Bot.Types;

namespace TeleBot_finish.Command
{
    public class HelpCommand : IBotCommand
    {
        public string Trigger => "/help";
        public async Task ExecuteAsync(Update update, ITelegramBotClient bot, long chatId)
        {
            await bot.SendTextMessageAsync(chatId, "Привет! Я OpenAI-бот. Отправь сообщение -- я передам его сторонней модели и верну ответ." +
                "\nЭтот бот делал Гриша, поэтому он и не работает.");
        }
    }
}
