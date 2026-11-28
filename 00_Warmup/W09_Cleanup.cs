using System;
using System.Collections.Generic;

namespace InterviewTasks.Warmup.Cleanup
{
    public static class Program
    {
        public static void Run()
        {
            var numbers = new List<int> { 1, 2, 2, 3, 4, 4 };

            for (int i = 0; i < numbers.Count; i++)
            {
                if (numbers[i] % 2 == 0)
                {
                    numbers.RemoveAt(i);
                }
            }

            Console.WriteLine(string.Join(",", numbers));

            try
            {
                foreach (int number in numbers)
                {
                    if (number == 3)
                    {
                        numbers.Remove(number);
                    }
                }
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("error");
            }

            Console.WriteLine(numbers.Count);
        }
    }
}
