using System;
using System.Collections.Generic;

namespace InterviewTasks.Warmup.Returns
{
    public static class Program
    {
        public static void Run()
        {
            int number = GetNumber();
            List<int> list = GetList();
            int result = Divide(1, 0);

            Console.WriteLine($"{number} {list.Count} {result}");
        }

        private static int GetNumber()
        {
            int value = 1;

            try
            {
                return value;
            }
            finally
            {
                value = 2;
            }
        }

        private static List<int> GetList()
        {
            var list = new List<int> { 1 };

            try
            {
                return list;
            }
            finally
            {
                list.Add(2);
            }
        }

        private static int Divide(int a, int b)
        {
            try
            {
                return a / b;
            }
            catch (DivideByZeroException)
            {
                Console.Write("catch ");
                return -1;
            }
            finally
            {
                Console.Write("finally ");
            }
        }
    }
}
