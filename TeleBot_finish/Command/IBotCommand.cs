using Telegram.Bot;
using Telegram.Bot.Types;

namespace TeleBot_finish.Command
{
    public interface IBotCommand
    {
        string Trigger { get; }
        Task ExecuteAsync(Update update, ITelegramBotClient bot, long chatId);
    }
}
