using System;

namespace InterviewTasks.Warmup.Score
{
    public static class Program
    {
        public static void Run()
        {
            int? score = null;
            string name = null;

            Console.WriteLine(score > 0);
            Console.WriteLine(score <= 0);
            Console.WriteLine(score + 1 == null);
            Console.WriteLine(score.GetValueOrDefault() + 1);
            Console.WriteLine(name?.Length > 0);
            Console.WriteLine((name + "a").Length);
        }
    }
}
