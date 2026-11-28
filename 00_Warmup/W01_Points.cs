using System;
using System.Collections.Generic;

namespace InterviewTasks.Warmup.Points
{
    public struct Point
    {
        public int X;
        public int Y;
    }

    public sealed class Marker
    {
        public Point Position;
    }

    public static class Program
    {
        public static void Run()
        {
            var first = new Point { X = 1, Y = 1 };
            Point second = first;
            second.X = 5;

            var markerA = new Marker { Position = first };
            Marker markerB = markerA;
            markerB.Position.X = 7;

            var list = new List<Point> { first };
            Point fromList = list[0];
            fromList.Y = 8;

            Point[] array = { first };
            array[0].Y = 9;

            Console.WriteLine($"{first.X} {second.X} {markerA.Position.X} {list[0].Y} {array[0].Y}");
        }
    }
}
