namespace Program
{
    static partial class Program
    {
        public static void Main()
        {
            ResourceManager.Init();
            Console.Write($"Токен: {ResourceManager.getToken()}");
        }
    }
}
