using System;

namespace InterviewTasks.Warmup.Numbers
{
    public static class Program
    {
        public static void Run()
        {
            int half = 5 / 2;
            float ratio = 1 / 2;
            bool isEqual = 0.1 + 0.2 == 0.3;

            int max = int.MaxValue;
            int next = max + 1;

            double middle = 2.5;
            double rounded = Math.Round(middle);
            int remainder = -7 % 3;

            Console.WriteLine($"{half} {ratio} {isEqual} {next} {rounded} {remainder}");
        }
    }
}
