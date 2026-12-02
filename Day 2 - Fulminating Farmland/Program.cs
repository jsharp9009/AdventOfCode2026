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


        

    }
}