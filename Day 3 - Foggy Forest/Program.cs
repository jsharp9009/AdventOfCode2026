using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace FoggyForest;

class Program
{
    static void Main(string[] args)
    {
        var input = File.ReadAllLines("input.txt");
        var trees = ParseInput(input);
        var squares = CountGridSquares(trees);
        Console.WriteLine($"Part 1: {squares} squares");
    }

    static int[][] ParseInput(string[] input)
    {
        List<List<int>> trees = new List<List<int>>();
        for (int y = 0; y < input.Length; y++)
        {
            trees.Add(new List<int>());
            for (int x = 0; x < input[y].Length; x++)
            {
                if (input[y][x] == '#')
                    trees[y].Add(x);
            }
        }

        return trees.Select(t => t.ToArray()).ToArray();
    }

    static int CountGridSquares(int[][] trees)
    {
        var squares = 0;
        for (int y = 0; y < trees.Length - 1; y++)
        {
            for (int xPos = 0; xPos < trees[y].Length - 1; xPos++)
            {
                var x = trees[y][xPos];
                for (int xNextPos = xPos + 1; xNextPos < trees[y].Length; xNextPos++)
                {
                    var nextX = trees[y][xNextPos];
                    var distance = nextX - x;
                    if (trees.Length > y + distance)
                    {
                        if (trees[y + distance].Contains(x)
                        && trees[y + distance].Contains(nextX))
                            squares++;
                    }
                }
            }
        }
        return squares;
    }
}