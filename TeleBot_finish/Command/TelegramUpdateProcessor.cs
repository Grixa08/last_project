using TeleBot_finish.Repositories.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace TeleBot_finish.Command
{
    public class TelegramUpdateProcessor
    {
        private readonly IEnumerable<IBotCommand> _commands;
        private readonly ITelegramBotClient _botClient;
        private readonly IChatApiClient _chatClient;

        public TelegramUpdateProcessor(IEnumerable<IBotCommand> commands,
            ITelegramBotClient botClient,
            IChatApiClient chatClient)
        {
            _commands = commands;
            _botClient = botClient;
            _chatClient = chatClient;
        }

        public async Task HandleAsync(Update update)
        {
            if (update.Message == null || update.Message.Type != MessageType.Text)
                return;

            var chatId = update.Message.Chat.Id;
            var text = update.Message.Text.Trim();

            if (text.StartsWith("/"))
            {
                var cmd = text.Split(' ', 2)[0];
                var command = _commands.FirstOrDefault(c => c.Trigger.Equals(cmd, StringComparison.OrdinalIgnoreCase));
                if (command != null)
                {
                    await command.ExecuteAsync(update, _botClient, chatId);
                    return;
                }
                else
                {
                    await _botClient.SendTextMessageAsync(chatId, "Неизвестная команда. Используйте /help");
                    return;
                }
            }

            string result;
            try
            {
                result = await _chatClient.SendMessageAsync(text);
            }
            catch (Exception ex)
            {
                await _botClient.SendTextMessageAsync(chatId, "Ошибка при вызове Chat API: " + ex.Message);
                return;
            }

            await _botClient.SendTextMessageAsync(chatId, result);
        }
    }
}
