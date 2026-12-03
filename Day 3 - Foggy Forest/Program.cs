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
        //var squares = CountGridSquares(trees);
        //Console.WriteLine($"Part 1: {squares} squares");

        var squares = CountRotatedSquares(trees);
        Console.WriteLine($"Part 2: {squares} squares");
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

    static int CountRotatedSquares(int[][] trees)
    {
        var squares = 0;
        for (int y = 0; y < trees.Length; y++)
        {
            foreach(var x in trees[y])
            {
                squares += CountRotatedSquaresFromPoint(trees, x, y);
            }
        }
        return squares;
    }

    static int CountRotatedSquaresFromPoint(int[][] trees, int x, int y)
    {
        int squares = 0;

        for(int nextY = y; nextY < trees.Length; nextY++)
        {
            foreach(var nextX in trees[nextY])
            {
                if(nextX <= x) continue;
                if(nextX == x && nextY == y) continue;

                var xOffset = nextX - x;
                var yOffset = nextY - y;

                if(xOffset < 0) continue;

                if(y + xOffset >= trees.Length || y + xOffset < 0) continue;
                if(nextY + xOffset >= trees.Length || nextY + xOffset < 0) continue;

                if(!trees[y + xOffset].Contains(x - yOffset)) continue;
                if(!trees[nextY + xOffset].Contains(nextX - yOffset)) continue;

                squares++;
            }
        }


        return squares;
    }
}