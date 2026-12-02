using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace DustyShed;

class Program
{
    static char[] waypoints = new[]{'r', 'o', 'y', 'g', 'b', 'v'};
    static void Main(string[] args)
    {
        var input = File.ReadAllLines("input.txt")[0].ToArray();
        var curPostion = 0;
        var travelled = 0;
        foreach(var stop in input)
        {
            var stopIndex = Array.IndexOf(waypoints, stop);
            if(curPostion >= stopIndex)
                travelled += stopIndex - curPostion + 6;
            else
                travelled += stopIndex - curPostion;
            
            curPostion = stopIndex;
        }

        Console.WriteLine($"Part 1: Traveled {travelled}");


        curPostion = 0;
        travelled = 0;

        var counts = waypoints.ToDictionary(s => s, s => input.Where(i => i == s).Count());
        travelled = counts['r'] * 6;
        for(int i = waypoints.Length - 1; i > 0; i--)
        {
            if(counts[waypoints[i]] == 0) continue;
            var stopIndex = Array.IndexOf(waypoints, waypoints[i]);
            if(curPostion >= stopIndex)
                travelled += stopIndex - curPostion + 6;
            else
                travelled += stopIndex - curPostion;
            
            curPostion = stopIndex;
            travelled += (counts[waypoints[i]] - 1) * 6;
        }

         Console.WriteLine($"Part 2: Traveled {travelled}");
    }
}