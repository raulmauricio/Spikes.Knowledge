using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Spikes.Knowledge.Concurrency
{
    internal class Concurrency
    {
        public static async Task Run()
        {
            Console.Clear();

            var sw = Stopwatch.StartNew();

            var usersTask =
                DrawProgressAsync("Users", 2);

            var ordersTask =
                DrawProgressAsync("Orders", 3);

            var productsTask =
                DrawProgressAsync("Products", 4);

            await Task.WhenAll(
                usersTask,
                ordersTask,
                productsTask);

            sw.Stop();

            Console.SetCursorPosition(0, 7);
            Console.WriteLine($"TOTAL: {sw.Elapsed}");
        }

        public static async Task DrawProgressAsync(string taskName, int row)
        {
            for (int i = 0; i <= 10; i++)
            {
                await Task.Delay(200);

                Console.SetCursorPosition(0, row);

                Console.Write(
                    $"{taskName,-10}[{new string('=', i)}{new string(' ', 10 - i)}] " +
                    $"Thread:{Environment.CurrentManagedThreadId}");
            }
        }
    }
}
