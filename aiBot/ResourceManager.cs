using IniParser;
using IniParser.Model;

namespace Program
{
    static partial class ResourceManager
    {
        private static string? token;
        private static IniData? data;

        private static void LoadConfig()
        {
            var parser = new FileIniDataParser();

            data = parser.ReadFile("../config.ini"); 
        }

        private static void LoadToken()
        {
            if (data != null && data.Sections.ContainsSection("Bot"))
            {
                if (data["Bot"].ContainsKey("TOKEN"))
                {
                    token = data["Bot"]["TOKEN"];
                }
            }
        }

        public static void Init()
        {
            LoadConfig();
            LoadToken();
        }

        public static string? getToken()
        {
            return token  ?? "Отсутствует";
        }
    }
}