using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ4_2
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            int N = 1500000;
            Random rand = new Random();

            int[] numbers = new int[N];
            for (int i = 0; i < N; i++)
            {
                numbers[i] = rand.Next();
            }

            Console.WriteLine("------------------------------------");

            double avgArrayList = MeasureAverage(() =>
            {
                ArrayList arrayList = new ArrayList();
                foreach (var num in numbers)
                {
                    arrayList.Add(num);
                }

                long sumA = 0;
                foreach (int num in arrayList)
                {
                    sumA += (int)num;
                }

                return sumA;
            }, out long memArrayList);

            Console.WriteLine($"Сценарій A (ArrayList): середній час = {avgArrayList:F2} мс, пам'ять = {memArrayList} мб");

            double avgList = MeasureAverage(() =>
            {
                List<int> list = new List<int>();
                foreach (var num in numbers)
                {
                    list.Add(num);
                }

                long sumB = 0;
                foreach (var num in list)
                {
                    sumB += num;
                }

                return sumB;
            }, out long memList);

            Console.WriteLine($"Сценарій B (List<int>): середній час = {avgList:F2} мс, пам'ять = {memList} мб");

            Console.WriteLine("------------------------------------");

            int x = 10;
            string formatted = string.Format("X={0}", x);
            string interpolated = $"X={x}";

            Console.WriteLine($"string.Format: {formatted}");
            Console.WriteLine($"Інтерполяція: {interpolated}");
            Console.WriteLine("------------------------------------");

            Console.WriteLine("Press any key...");
            Console.ReadKey();
        }

        static double MeasureAverage(Func<long> action, out long memoryMB, int repeats = 3)
        {
            var stopwatch = new Stopwatch();
            double totalTime = 0;

            action();

            for (int i = 0; i < repeats; i++)
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();

                long memBefore = GC.GetTotalMemory(true);
                stopwatch.Restart();

                action();

                stopwatch.Stop();
                long memAfter = GC.GetTotalMemory(false);

                totalTime += stopwatch.Elapsed.TotalMilliseconds;
                memoryMB = (memAfter - memBefore) / 1024 / 1024;
            }

            memoryMB = GC.GetTotalMemory(false) / 1024 / 1024;
            return totalTime / repeats;
        }


    }
}
