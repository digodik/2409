using DZ04;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ04
{
    internal class Program
    {
        public static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            TimeInterval t1 = new TimeInterval(9, 30, 11, 15);
            TimeInterval t2 = new TimeInterval("9:30-11:15");
            TimeInterval t3 = new TimeInterval("11:20-11:30");

            Console.WriteLine($"t1: {t1}");
            Console.WriteLine($"t2: {t2}");

            Console.WriteLine("----------------------------------");

            Console.WriteLine($"t1 = t2:(Equals) {t1.Equals(t2)}");
            Console.WriteLine($"t1 = t2:(==) {t1 == t2}");

            Console.WriteLine($"t1 = t3:(Equals) {t1.Equals(t3)}");
            Console.WriteLine($"t1 = t3:(==) {t1 == t3}\n");

            Console.WriteLine($"t1 = t2:(!Equals) {!t1.Equals(t2)}");
            Console.WriteLine($"t1 = t2:(!=) {t1 != t2}");

            Console.WriteLine($"t1 = t3:(!Equals) {!t1.Equals(t3)}");
            Console.WriteLine($"t1 = t3:(!=) {t1 != t3}");

            Console.WriteLine("----------------------------------");

            Console.WriteLine($"t1: {t1}");
            Console.WriteLine($"t1 + 45 хв = {t1 + 45}");
            Console.WriteLine($"t1 - 100 хв = {t1 - 100}");
            //Console.WriteLine($"t1 - 900 хв = {t1 - 900}");    // це викличить помилку
            //Console.WriteLine($"t1 + 1200 хв = {t1 + 1200}");  // це викличить помилку

            Console.WriteLine("----------------------------------");

            Console.WriteLine($"Час в інтервалі t1: {t1.Length()} хв");
            Console.WriteLine($"Час в інтервалі t3: {t3.Length()} хв");

            Console.WriteLine("----------------------------------");

            Console.WriteLine($"t1 та t2 перетинаються: {t1.Overlaps(t2)}");
            Console.WriteLine($"t1 та t3 перетинаються: {t1.Overlaps(t3)}");
            Console.WriteLine($"t2 та t3 перетинаються: {t2.Overlaps(t3)}");

            Console.WriteLine("----------------------------------");

            Console.WriteLine($"t3 має як мінімум 679 хв: {t3.Overlaps(679)}");
            Console.WriteLine($"t3 має як мінімум 680 хв: {t3.Overlaps(680)}");
            Console.WriteLine($"t3 має як мінімум 685 хв: {t3.Overlaps(685)}");
            Console.WriteLine($"t3 має як мінімум 690 хв: {t3.Overlaps(690)}");
            Console.WriteLine($"t3 має як мінімум 691 хв: {t3.Overlaps(691)}");

            Console.WriteLine("----------------------------------");

            Console.WriteLine($"t1[0] = {t1[0]}");
            Console.WriteLine($"t1[1] = {t1[1]}");
            Console.WriteLine($"t1[\"start\"] = {t1["start"]}");
            Console.WriteLine($"t1[\"end\"] = {t1["end"]}");

            Console.WriteLine("----------------------------------");

            int len = (int)t1;
            Console.WriteLine($"(int)t1 = {(int)t1} хв");

            Console.WriteLine("----------------------------------");

            HashSet<TimeInterval> set = new HashSet<TimeInterval>();
            set.Add(t1);
            set.Add(t2);
            set.Add(t3);
            Console.WriteLine($"Кількість елементів в HashSet: {set.Count}");

            Console.WriteLine("----------------------------------");

            Console.WriteLine("Press any Key.....");
            Console.ReadKey();

        }
    }
}