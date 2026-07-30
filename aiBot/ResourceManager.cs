using DotNetEnv;
using EasyLog;
using EasyLog.LogTypes;

namespace Program
{
    internal static class ResourceManager
    {
        private static string? token;
        private static string? apiKey;

        public static void initData()
        {
            Env.Load(path: "../config.env");

            if (!string.IsNullOrEmpty(Env.GetString("TOKEN")) && !string.IsNullOrEmpty(Env.GetString("API_KEY")))
            {
                token = Env.GetString("TOKEN");
                apiKey = Env.GetString("API_KEY");
            }
            else
            {
                Log.WriteLine<Error>("Ошибка подгрузки ресурсов из env!");
            }
        }
        public static string? GetToken()
        {
            return token;
        }
        public static string? GetApiKey()
        {
            return apiKey;
        }
    }
}