using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Spikes.Knowledge.Concurrency
{
    public static class Parallelism
    {
        public static void Run()
        {
            Console.Clear();

            var sw = Stopwatch.StartNew();

            Parallel.Invoke(
                () => DrawCpuWork("Users", 2),
                () => DrawCpuWork("Orders", 3),
                () => DrawCpuWork("Products", 4));

            sw.Stop();

            Console.SetCursorPosition(0, 7);
            Console.WriteLine($"TOTAL: {sw.Elapsed}");
        }

        static void DrawCpuWork(string taskName, int row)
        {
            for (int i = 0; i <= 10; i++)
            {
                double total = 0;

                for (int j = 0; j < 10_000_000; j++)
                {
                    total += Math.Sqrt(j);
                }

                Console.SetCursorPosition(0, row);

                Console.Write(
                    $"{taskName,-10}[{new string('=', i)}{new string(' ', 10 - i)}] " +
                    $"Thread:{Environment.CurrentManagedThreadId}");
            }
        }
    }
}
