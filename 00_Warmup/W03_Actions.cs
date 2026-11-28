using System;
using System.Collections.Generic;

namespace InterviewTasks.Warmup.Actions
{
    public static class Program
    {
        public static void Run()
        {
            var actions = new List<Action>();
            int[] values = { 0, 1, 2 };

            for (int i = 0; i < values.Length; i++)
            {
                actions.Add(() => Console.Write(i));
            }

            foreach (int value in values)
            {
                actions.Add(() => Console.Write(value));
            }

            foreach (Action action in actions)
            {
                action();
            }

            Console.WriteLine();
        }
    }
}
