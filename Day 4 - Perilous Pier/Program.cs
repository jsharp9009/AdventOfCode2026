using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace PerilousPier;

class Program
{
    static void Main(string[] args)
    {
        var input = File.ReadAllLines("input.txt");
        var total = 0;
        foreach(var line in input)
        {
            total += FindMinPattern(line.ToArray());
        }

        Console.WriteLine($"Part 1: {total}");

        var largeBarcode = string.Concat(input);

        total = FindMinPattern(largeBarcode.ToArray());
        Console.WriteLine($"Part 2: {total}");
    }

    static int FindMinPattern(char[] barcode)
    {
        bool valid = true;
        for(int i = 1; i <= barcode.Length; i++)
        {
            valid = true;
            var canidate = barcode.Take(i).ToArray();
            for(int n = 0; n < barcode.Length && valid; n++)
            {
                if(canidate[n % i] == '?')
                {
                    canidate[n%i] = barcode[n];
                }
                else
                {
                    if(barcode[n] == '?') continue;
                    else if(barcode[n] != canidate[n%i]) valid = false;
                }
            }

            if(valid) return i;
        }
        return -1;
    }
}