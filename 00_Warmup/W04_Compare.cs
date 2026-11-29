using System;

namespace InterviewTasks.Warmup.Compare
{
    public static class Program
    {
        public static void Run()
        {
            object first = 10;
            object second = 10;
            int number = 10;
            long bigNumber = 10;
            string text = "hello";
            string built = new string(text.ToCharArray());
            object firstText = text;
            object secondText = built;

            Console.WriteLine(first == second);
            Console.WriteLine(first.Equals(second));
            Console.WriteLine(number == bigNumber);
            Console.WriteLine(number.Equals(bigNumber));
            Console.WriteLine(text == built);
            Console.WriteLine(firstText == secondText);
        }
    }
}
