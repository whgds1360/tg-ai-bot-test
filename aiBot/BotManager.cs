using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using EasyLog;
using EasyLog.LogTypes;

namespace Program
{
    internal static class BotManager
    {
        private static TelegramBotClient? botClient;
        private static CancellationTokenSource? cancel;

        public static void ConnectClient()
        {   
            if (!string.IsNullOrEmpty(ResourceManager.GetToken()))
            {
                botClient = new TelegramBotClient(ResourceManager.GetToken()!);
                cancel = new CancellationTokenSource();
            }
            else
            {
                Log.WriteLine<Error>("Ошибка инициализации клиента бота!");
            }  
        }
        public static async Task Start()
        {   
            if (botClient != null)
            {
                botClient.StartReceiving(
                    updateHandler: HandleUpdate,
                    pollingErrorHandler: HandlePollingError,
                    receiverOptions: new() { AllowedUpdates = new[] {UpdateType.Message} },
                    cancellationToken: cancel!.Token
                    );

                Log.WriteLine<Info>("Бот успешно запущен!");
            }
            else
            {
                Log.WriteLine<Info>("Ошибка запуска бота!");
            }
        }
        private static async Task HandleUpdate(ITelegramBotClient bot, Update update, CancellationToken cancel)
        {
            if (update.Message is not { Text: { } messageText } message) return;
            await bot.SendTextMessageAsync(
                chatId: message.Chat.Id,
                text: await RequestManager.SendRequest(message: message.Text)?? "Ошибка ответа, попробуйте позже!",
                cancellationToken: cancel
                );
        }
        private static async Task<Task> HandlePollingError(ITelegramBotClient bot, Exception ex, CancellationToken cancel)
        {
            Log.WriteLine<Error>($"Ошибка лонга: {ex.Message}");
            return Task.CompletedTask;
        }

        public static void Stop()
        {
            cancel?.Cancel();
            Log.WriteLine<Info>("Бот остановлен!");
        }
    }
}