using System;

namespace InterviewTasks.Warmup.Compare
{
    public static class Program
    {
        public static void Run()
        {
            object boxedA = 10;
            object boxedB = 10;
            int number = 10;
            long bigNumber = 10;
            string text = "hello";
            string built = new string(text.ToCharArray());
            object textAsObject = text;
            object builtAsObject = built;

            Console.WriteLine(boxedA == boxedB);
            Console.WriteLine(boxedA.Equals(boxedB));
            Console.WriteLine(number == bigNumber);
            Console.WriteLine(number.Equals(bigNumber));
            Console.WriteLine(text == built);
            Console.WriteLine(textAsObject == builtAsObject);
        }
    }
}
