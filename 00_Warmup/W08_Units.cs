using System;

namespace InterviewTasks.Warmup.Units
{
    public class Unit
    {
        public Unit()
        {
            Console.Write(GetName() + " ");
        }

        public virtual string GetName()
        {
            return "unit";
        }

        public string GetKind()
        {
            return "base";
        }
    }

    public class Hero : Unit
    {
        private readonly string _name = "hero";
        private readonly string _title;

        public Hero()
        {
            _title = "sir";
        }

        public override string GetName()
        {
            return _title + "-" + _name;
        }

        public new string GetKind()
        {
            return "derived";
        }
    }

    public static class Program
    {
        public static void Run()
        {
            Unit unit = new Hero();

            Console.WriteLine(unit.GetName() + " " + unit.GetKind());
        }
    }
}
