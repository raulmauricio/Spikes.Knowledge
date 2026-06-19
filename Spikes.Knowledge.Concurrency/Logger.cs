namespace Spikes.Knowledge.Concurrency
{
    public static class Logger
    {
        public static void Log(string message)
        {
            Console.WriteLine(
                $"[{DateTime.Now:HH:mm:ss.fff}] " +
                $"[Thread:{Environment.CurrentManagedThreadId}] " +
                $"{message}");
        }
    }
}
