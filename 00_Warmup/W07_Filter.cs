using System;
using System.Collections.Generic;
using System.Linq;

namespace InterviewTasks.Warmup.Filter
{
    public static class Program
    {
        public static void Run()
        {
            var numbers = new List<int> { 1, 2, 3, 4 };
            int threshold = 2;

            IEnumerable<int> query = numbers.Where(number => number > threshold);
            List<int> snapshot = query.ToList();

            threshold = 3;
            numbers.Add(5);
            numbers.Add(6);

            Console.WriteLine($"{snapshot.Count} {query.Count()}");
        }
    }
}
