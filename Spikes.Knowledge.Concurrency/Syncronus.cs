using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Spikes.Knowledge.Concurrency
{
    public static class Syncronus
    {
        public static void Run()
        {
            Console.Clear();

            var sw = Stopwatch.StartNew();

            DrawProgressSync("Users", 2);
            DrawProgressSync("Orders", 3);
            DrawProgressSync("Products", 4);

            sw.Stop();

            Console.SetCursorPosition(0, 7);
            Console.WriteLine($"TOTAL: {sw.Elapsed}");
        }

        public static void DrawProgressSync(string taskName, int row)
        {
            Console.SetCursorPosition(0, row);
            Console.Write($"{taskName,-10}[          ] Thread:{Environment.CurrentManagedThreadId}");

            for (int i = 1; i <= 10; i++)
            {
                Thread.Sleep(200);

                Console.SetCursorPosition(0, row);

                Console.Write(
                    $"{taskName,-10}[{new string('=', i)}{new string(' ', 10 - i)}] " +
                    $"Thread:{Environment.CurrentManagedThreadId}");
            }
        }
    }
}
