using System;
using System.Collections.Generic;

namespace InterviewTasks.Warmup.Calls
{
    public static class Program
    {
        public static void Run()
        {
            var numbers = new List<int> { 1, 2, 3 };
            string name = "a";
            int count = 1;

            Append(numbers);
            Replace(numbers);
            Rename(name);
            Increment(count);
            IncrementByRef(ref count);

            Console.WriteLine($"{numbers.Count} {name} {count}");
        }

        private static void Append(List<int> list)
        {
            list.Add(4);
        }

        private static void Replace(List<int> list)
        {
            list = new List<int>();
            list.Add(5);
        }

        private static void Rename(string value)
        {
            value += "b";
        }

        private static void Increment(int value)
        {
            value++;
        }

        private static void IncrementByRef(ref int value)
        {
            value++;
        }
    }
}
