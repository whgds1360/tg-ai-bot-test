using EasyLog;
using EasyLog.LogTypes;

namespace Program
{
    internal static class Program
    {
        public static async Task Main()
        {
            ResourceManager.initData();
            RequestManager.ConnectClient();
            BotManager.ConnectClient();

            await BotManager.Start();

            Log.WriteLine<Info>("Нажмите любую клавишу для остановки...");
            Console.ReadKey();
    
            BotManager.Stop();
        }
    }
}
