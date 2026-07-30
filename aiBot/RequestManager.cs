using Groq;
using EasyLog;
using EasyLog.LogTypes;

namespace Program
{
    internal static class RequestManager
    {
       private static GroqClient? client;

       public static void ConnectClient()
        {
            if (!string.IsNullOrEmpty(ResourceManager.GetApiKey()))
            {
                client = new GroqClient(ResourceManager.GetApiKey()!);
                Log.WriteLine<Info>("Клиент инициализирован!");
            }
            else
            {
                Log.WriteLine<Info>("Ошибка инициализации клиента AI!");
            }
        }
       public static async Task<string?> SendRequest(string message)
        {   
            var request = new CreateChatCompletionRequest
            {
                Model = CreateChatCompletionRequestModel.Llama3370bVersatile,
                Messages = [
                    new ChatCompletionRequestUserMessage { 
                        Role = ChatCompletionRequestUserMessageRole.User, 
                        Content = message 
                    }
                ]
            };

            if (client != null)
            {
                var response = await client.Chat.CreateChatCompletionAsync(request);
                var text = response.Choices[0].Message.Content;

                if (!string.IsNullOrEmpty(text))
                {   
                    Log.WriteLine<Info>("Ответ получен!");
                    return text;
                }

                else
                {
                    Log.WriteLine<EasyLog.LogTypes.Error>("Прителе пустой ответ от нейро!");
                }
            }
            return null;
        }
    }
}
