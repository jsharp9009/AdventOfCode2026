using System;
using System.IO;
using System.Linq;

namespace DustyShed;

class Program
{
    static void Main(string[] args)
    {
        var input = File.ReadAllLines("input.txt").Select(s => int.Parse(s));
        var ordered = input.Distinct().OrderByDescending(s => input.Count(i => i == s));
        var top3 = ordered.Take(3).ToArray();
        var answer1 = top3[0] * top3[1] * top3[2];
        Console.WriteLine($"Part 1: {answer1}");

        var bottom3 = ordered.TakeLast(3).ToArray();
        var answer2 = bottom3[0] * bottom3[1] * bottom3[2];
        Console.WriteLine($"Part 2: {answer2}");
    }
}